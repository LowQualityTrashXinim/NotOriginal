using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalProjectiles;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Projectiles
{
	/// <summary>
	/// Telegraphed beam. Starts at its spawn point. ai[0] = angle, ai[1] = colour, ai[2] = NPC to follow + 1 (0 = fixed).
	/// velocity.X = turn speed per tick, velocity.Y = length (default 1400).
	/// Warns for <see cref="Warning"/> ticks, then deals damage for <see cref="Active"/> ticks.
	/// </summary>
	public class HBeam : ModProjectile
	{
		public const int Warning = 45;
		public const int Active = 24;

		public override string Texture => "NotOriginal/Content/Projectiles/HOrb";

		private float FullLength => Projectile.velocity.Y > 0 ? Projectile.velocity.Y : 1400f;

		/// <summary>localAI[1] is how far it gets before a wall, for regular enemies' beams.</summary>
		private float Length => WalledShot.Is(Projectile) ? Projectile.localAI[1] : FullLength;

		public override void SetDefaults() {
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.hostile = true;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = Warning + Active;
		}

		public override bool ShouldUpdatePosition() => false;

		public override void AI() {
			int follow = (int)Projectile.ai[2] - 1;
			if (follow >= 0 && follow < Main.maxNPCs && Main.npc[follow].active) {
				Projectile.Center = Main.npc[follow].Center;
			}
			Projectile.ai[0] += Projectile.velocity.X;
			if (WalledShot.Is(Projectile)) Projectile.localAI[1] = Sight.Reach(Projectile.Center, Projectile.ai[0], FullLength);
			Projectile.localAI[0]++;
			if (Projectile.localAI[0] == Warning) {
				SoundEngine.PlaySound(SoundID.Item122 with { Volume = 0.5f }, Projectile.Center);
			}
		}

		public override bool CanHitPlayer(Player target) => Projectile.localAI[0] >= Warning;

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			float _ = 0f;
			Vector2 end = Projectile.Center + Projectile.ai[0].ToRotationVector2() * Length;
			return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, end, 18f, ref _);
		}

		public override bool PreDraw(ref Color lightColor) {
			Vector2 end = Projectile.Center + Projectile.ai[0].ToRotationVector2() * Length;
			Color c = HColor.Of(Projectile.ai[1]);
			c.A = 0;
			if (Projectile.localAI[0] < Warning) {
				float t = Projectile.localAI[0] / Warning;
				W5.DrawLine(Projectile.Center, end, c * (0.25f + 0.35f * t), 2f + 2f * t);
			}
			else {
				float t = Math.Min(1f, Projectile.timeLeft / 8f);
				W5.DrawLine(Projectile.Center, end, c * 0.8f * t, 26f * t);
				W5.DrawLine(Projectile.Center, end, new Color(255, 255, 255, 0) * t, 9f * t);
			}
			return false;
		}
	}
}
