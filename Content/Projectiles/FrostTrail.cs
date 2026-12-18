using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Buffs;

namespace NotOriginal.Content.Projectiles
{
	/// <summary>Frostbore Rifle trail segment: a patch of frozen air that chills.</summary>
	public class FrostTrail : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/FrostPatch";

		public override void SetDefaults() {
			Projectile.width = 18;
			Projectile.height = 18;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 90;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 30;
		}

		public override void AI() {
			Projectile.velocity = Vector2.Zero;
			Projectile.Opacity = Projectile.timeLeft / 90f;
			if (Main.rand.NextBool(6)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.IceTorch, 0, 0, 100, default, 0.8f).noGravity = true;
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<Chilled>(), 120);

		public override Color? GetAlpha(Color lightColor) => new Color(200, 240, 255, 60) * Projectile.Opacity * 0.7f;
	}
}
