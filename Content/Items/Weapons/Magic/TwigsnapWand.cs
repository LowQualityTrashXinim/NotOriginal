using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.Weapons.Magic
{
	/// <summary>Dropped by Sapling Sprites. Twigs snap in two on enemies; on the ground they become snares (up to six) that snap at whatever crosses them.</summary>
	public class TwigsnapWand : SimpleMagicWeapon
	{
		public override void SetStaticDefaults() => Item.staff[Type] = true;

		public override void SetDefaults() => Defaults(11, 5, 22, ModContent.ProjectileType<SnapTwig>(), 9f, ItemRarityID.Blue, Item.sellPrice(silver: 40), SoundID.Item8);
	}

	/// <summary>Twigsnap twig. Hits an enemy: snaps in two. Lands on the ground: becomes a snare that snaps at the first enemy to cross it.</summary>
	public class SnapTwig : ModProjectile
	{
		private bool Snare => Projectile.ai[0] == 1;

		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 120;
		}

		public override bool? CanDamage() => Snare ? false : null;

		public override void AI() {
			if (Snare) {
				Projectile.velocity = Vector2.Zero;
				if (Projectile.owner == Main.myPlayer && TargetingHelper.ClosestTarget(Projectile.Center, 30f) != null) {
					Projectile.Kill();
				}
				return;
			}
			Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.12f, 12f);
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		}

		public override bool OnTileCollide(Vector2 oldVelocity) {
			if (Snare) {
				return false;
			}
			if (Projectile.owner == Main.myPlayer) {
				R2.Cap(Projectile.owner, Type, 7);
			}
			Projectile.ai[0] = 1;
			Projectile.timeLeft = 900;
			Projectile.rotation = MathHelper.PiOver2;
			Projectile.netUpdate = true;
			return false;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Projectile.owner == Main.myPlayer) {
				for (int i = -1; i <= 1; i += 2) {
					Projectile p = R2.Spawn(Projectile, Projectile.Center, Projectile.velocity.RotatedBy(i * 0.5f) * 0.7f, Type, Projectile.damage / 2);
					p.timeLeft = 30;
				}
			}
		}

		public override void OnKill(int timeLeft) {
			if (Snare && Projectile.owner == Main.myPlayer && timeLeft > 0) {
				W5.Burst(Projectile.GetSource_FromThis(), Projectile.Center, 40f, Projectile.damage * 2, 4f, Projectile.owner, W5Style.Leaf, DamageClass.Magic);
			}
			SoundEngine.PlaySound(SoundID.Dig with { Pitch = 0.6f, Volume = 0.5f }, Projectile.Center);
		}
	}
}
