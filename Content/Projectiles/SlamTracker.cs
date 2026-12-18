using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Content.Projectiles
{
	/// <summary>Meteor Anklet: follows a slammed enemy (ai[0]) and strikes it when it hits the ground.</summary>
	public class SlamTracker : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/EchoStrike";

		public override void SetDefaults() {
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 90;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override bool? CanDamage() => Projectile.localAI[1] == 1f ? null : false;

		public override bool? CanHitNPC(NPC target) => target.whoAmI == (int)Projectile.ai[0] ? null : false;

		public override void AI() {
			int i = (int)Projectile.ai[0];
			if (i < 0 || i >= Main.maxNPCs || !Main.npc[i].active) {
				Projectile.Kill();
				return;
			}
			NPC npc = Main.npc[i];
			Projectile.Center = npc.Center;
			Projectile.localAI[0]++;
			if (Main.rand.NextBool(2)) {
				Dust.NewDustDirect(npc.position, npc.width, 4, DustID.Torch, 0, -2f, 100, default, 1.2f).noGravity = true;
			}
			bool grounded = Projectile.localAI[0] > 4 && (npc.collideY || Collision.SolidCollision(npc.BottomLeft, npc.width, 4));
			if (Projectile.localAI[1] == 0f && grounded) {
				Projectile.localAI[1] = 1f;
				Projectile.Resize(Math.Max(npc.width, 40) + 20, Math.Max(npc.height, 40) + 20);
				Projectile.Center = npc.Center;
				Projectile.timeLeft = 3;
				SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.6f }, npc.Bottom);
				for (int k = 0; k < 20; k++) {
					Dust.NewDustPerfect(npc.Bottom, DustID.Smoke, new Vector2(Main.rand.NextFloat(-5, 5), Main.rand.NextFloat(-3, 0)), 100, default, 1.4f);
				}
			}
		}

		public override bool PreDraw(ref Color lightColor) => false;
	}
}
