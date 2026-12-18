using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Projectiles
{
	/// <summary>Puppeteer's Strings: the ghost of a killed enemy (ai[0] = NPC type) that fights for you for 5 seconds.</summary>
	public class PuppetGhost : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/EchoStrike";

		public override void SetDefaults() {
			Projectile.width = 30;
			Projectile.height = 30;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 300;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		public override void AI() {
			if (Projectile.localAI[0] == 0f) {
				Projectile.localAI[0] = 1f;
				int type = (int)Projectile.ai[0];
				if (type > 0 && type < NPCLoader.NPCCount && ContentSamples.NpcsByNetId.TryGetValue(type, out NPC sample)) {
					Projectile.Resize(Math.Clamp(sample.width, 16, 80), Math.Clamp(sample.height, 16, 80));
				}
				for (int i = 0; i < 12; i++) {
					Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Shadowflame, 0, -2f).noGravity = true;
				}
			}
			NPC target = TargetingHelper.ClosestTarget(Projectile.Center, 600f);
			Vector2 goal = target != null ? target.Center : Main.player[Projectile.owner].Center + new Vector2(0, -60);
			Vector2 desired = (goal - Projectile.Center).SafeNormalize(Vector2.Zero) * (target != null ? 9f : 6f);
			Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.08f);
			Projectile.spriteDirection = Projectile.velocity.X > 0 ? 1 : -1;
			Projectile.Opacity = Math.Min(1f, Projectile.timeLeft / 30f);
			if (Main.rand.NextBool(5)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Shadowflame, 0, 0, 100, default, 0.8f).noGravity = true;
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			int type = (int)Projectile.ai[0];
			if (type <= 0 || type >= NPCLoader.NPCCount) {
				return false;
			}
			Main.instance.LoadNPC(type);
			Texture2D tex = TextureAssets.Npc[type].Value;
			int frames = Math.Max(1, Main.npcFrameCount[type]);
			int frameHeight = tex.Height / frames;
			int frame = (int)(Main.GameUpdateCount / 6) % frames;
			Rectangle src = new Rectangle(0, frame * frameHeight, tex.Width, frameHeight);
			SpriteEffects fx = Projectile.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
			Color c = new Color(170, 120, 255, 60) * 0.75f * Projectile.Opacity;
			Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, src, c, 0f, src.Size() / 2f, 1f, fx, 0);
			return false;
		}
	}
}
