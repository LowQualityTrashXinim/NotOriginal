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
	/// <summary>Column warning, then a hazard that falls from above. ai[0] = colour, ai[1] = warning ticks.</summary>
	public class HFalling : HShard
	{
		public override string Texture => "NotOriginal/Content/Projectiles/HShard";

		private int Warn => Math.Max(10, (int)Projectile.ai[1]);

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.timeLeft = 400;
		}

		public override void AI() {
			Projectile.localAI[1]++;
			if (Projectile.localAI[1] < Warn) {
				Projectile.velocity = Vector2.Zero;
				Projectile.Opacity = Projectile.localAI[1] / Warn;
				if (Main.netMode != NetmodeID.Server && Main.rand.NextBool(3)) {
					Dust.NewDustPerfect(Projectile.Center + new Vector2(0, Main.rand.NextFloat(0, 600)), DustID.RainbowMk2, Vector2.Zero, 150,
						HColor.Of(Projectile.ai[0]), 0.7f).noGravity = true;
				}
			}
			else if (Projectile.localAI[1] == Warn) {
				Projectile.velocity = new Vector2(0, 16f);
			}
			Projectile.rotation = MathHelper.Pi;
			Lighting.AddLight(Projectile.Center, HColor.Of(Projectile.ai[0]).ToVector3() * 0.4f);
		}

		public override bool CanHitPlayer(Player target) => Projectile.localAI[1] >= Warn;
	}
}
