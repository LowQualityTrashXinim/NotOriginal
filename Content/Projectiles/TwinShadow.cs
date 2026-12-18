using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;

namespace NotOriginal.Content.Projectiles
{
	/// <summary>Twin Soul: your shadow, 1.5 s behind you on your own path. Damages enemies it passes through.</summary>
	public class TwinShadow : ModProjectile
	{
		public const int Delay = 90;

		public override void SetStaticDefaults() {
			Main.projFrames[Type] = 1;
		}

		public override void SetDefaults() {
			Projectile.width = 20;
			Projectile.height = 42;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 2;
			Projectile.netImportant = true;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 30;
		}

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			Wave5Player w5 = owner.GetModPlayer<Wave5Player>();
			if (owner.dead || !owner.active || !w5.twinSoul) {
				Projectile.Kill();
				return;
			}
			Projectile.timeLeft = 2;
			Vector2 old = Projectile.Center;
			Projectile.Center = w5.CenterAgo(Delay);
			Projectile.velocity = Vector2.Zero;
			if (Projectile.Center.X != old.X) {
				Projectile.spriteDirection = Projectile.Center.X > old.X ? 1 : -1;
			}
			if (Main.rand.NextBool(4)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Shadowflame, 0, 0, 100, default, 0.8f).noGravity = true;
			}
		}

		public override bool ShouldUpdatePosition() => false;

		public override Color? GetAlpha(Color lightColor) => new Color(120, 110, 200, 80) * 0.8f;
	}
}
