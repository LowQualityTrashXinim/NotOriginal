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

namespace NotOriginal.Content.Items.Weapons.Ranged
{
	/// <summary>Dropped by Echo Archers. Each shot is replayed twice by echo arrows from where you stood, a beat apart.</summary>
	public class HollowLongbow : W5Gun
	{
		public override void SetDefaults() => Gun(40, 24, AmmoID.Arrow, 10f, ItemRarityID.LightRed, Item.sellPrice(gold: 3), SoundID.Item5, 22, 48);

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
			for (int i = 1; i <= 2; i++) {
				Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<HollowEcho>(), (int)(damage * 0.5f), knockback, player.whoAmI, 0, i * 15);
			}
			return false;
		}
	}

	/// <summary>
	/// Hollow Longbow echo: replays your shot from where you stood. It waits ai[1] ticks, invisible and harmless, then flies.
	/// </summary>
	public class HollowEcho : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 8;
			ProjectileID.Sets.TrailingMode[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 2;
			Projectile.timeLeft = 240;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		private bool Waiting => Projectile.localAI[0] < Projectile.ai[1];

		public override bool? CanDamage() => Waiting ? false : null;

		public override bool ShouldUpdatePosition() => !Waiting;

		public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac) {
			return !Waiting;
		}

		public override void AI() {
			Projectile.localAI[0]++;
			if (Waiting) {
				Projectile.Opacity = 0f;
				return;
			}
			if (Projectile.localAI[0] == Projectile.ai[1] + 1) {
				SoundEngine.PlaySound(SoundID.Item5 with { Pitch = 0.4f, Volume = 0.5f }, Projectile.Center);
			}
			Projectile.Opacity = 0.8f;
			Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.05f, 14f);
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			Lighting.AddLight(Projectile.Center, 0.4f, 0.3f, 0.8f);
		}

		public override bool PreDraw(ref Color lightColor) {
			if (Waiting) {
				return false;
			}
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(190, 170, 255, 120), 0.6f, 0.08f);
			return false;
		}
	}
}
