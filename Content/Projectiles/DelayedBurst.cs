using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Projectiles
{
	/// <summary>A burst that goes off after ai[0] ticks. ai[1] = radius, ai[2] = <see cref="W5Style"/>. The spawner sets DamageType.</summary>
	public class DelayedBurst : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/EchoStrike";

		public override void SetDefaults() {
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.friendly = false;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 600;
		}

		public override bool ShouldUpdatePosition() => false;

		public override void AI() {
			Projectile.localAI[0]++;
			W5Style style = (W5Style)(int)Projectile.ai[2];
			if (Main.rand.NextBool(2)) {
				Vector2 off = Main.rand.NextVector2CircularEdge(Projectile.ai[1], Projectile.ai[1]);
				Dust.NewDustPerfect(Projectile.Center + off, W5.DustOf(style), -off * 0.02f, 100, default, 0.9f).noGravity = true;
			}
			if (Projectile.localAI[0] >= Projectile.ai[0]) {
				if (Projectile.owner == Main.myPlayer) {
					W5.Burst(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.ai[1], Projectile.damage, 3f, Projectile.owner, style, Projectile.DamageType);
				}
				Projectile.Kill();
			}
		}

		public override bool PreDraw(ref Color lightColor) => false;
	}
}
