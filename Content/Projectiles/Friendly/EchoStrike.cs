using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Content.Projectiles.Friendly
{
	/// <summary>
	/// Sticks to an NPC (ai[0] = npc index), waits <see cref="Delay"/> ticks, then hits it once.
	/// Used by the Echo Cleaver and the Resonant armor set bonus. Uses DamageClass.Default so the
	/// already-boosted damage is not boosted again.
	/// </summary>
	public class EchoStrike : ModProjectile
	{
		public const int Delay = 18;
		private ref float TargetIndex => ref Projectile.ai[0];
		private ref float Timer => ref Projectile.localAI[0];

		public override void SetDefaults() {
			Projectile.width = 48;
			Projectile.height = 48;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Default;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = Delay + 14;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Timer++;
			int index = (int)TargetIndex;
			if (index >= 0 && index < Main.maxNPCs && Main.npc[index].active) {
				Projectile.Center = Main.npc[index].Center;
			}
			if (Timer == Delay) {
				SoundEngine.PlaySound(SoundID.Item29 with { Volume = 0.35f, Pitch = 0.6f }, Projectile.Center);
				for (int i = 0; i < 10; i++) {
					Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.PurpleTorch, Main.rand.NextVector2Circular(4f, 4f), 100, default, 1.3f);
					d.noGravity = true;
				}
			}
		}

		public override bool? CanHitNPC(NPC target) {
			if (Timer < Delay || Timer > Delay + 2) {
				return false;
			}
			return target.whoAmI == (int)TargetIndex ? null : false;
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			float progress;
			float alpha;
			if (Timer < Delay) {
				progress = Timer / Delay;
				alpha = progress * 0.6f;
				progress = 1.4f - progress * 0.8f; // contracts while charging
			}
			else {
				progress = 0.6f + (Timer - Delay) / 14f * 0.8f; // expands on the hit
				alpha = 1f - (Timer - Delay) / 14f;
			}
			Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, new Color(200, 170, 255, 0) * alpha, Timer * 0.1f, tex.Size() / 2f, progress, SpriteEffects.None, 0);
			return false;
		}
	}
}
