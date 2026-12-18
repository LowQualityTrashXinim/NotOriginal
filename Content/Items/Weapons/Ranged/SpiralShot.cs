using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Ranged
{
	public class SpiralShot : ModItem
	{
		public override void SetDefaults() {
			Item.width = 52;
			Item.height = 24;
			Item.damage = 54;
			Item.DamageType = DamageClass.Ranged;
			Item.useTime = 14;
			Item.useAnimation = 14;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 2f;
			Item.value = Item.sellPrice(gold: 7);
			Item.rare = ItemRarityID.Lime;
			Item.UseSound = SoundID.Item41;
			Item.autoReuse = true;
			Item.shoot = ProjectileID.Bullet;
			Item.useAmmo = AmmoID.Bullet;
			Item.shootSpeed = 12f;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			// Firing without pause widens the helix (three steps); a wider helix hits 15% harder per step.
			Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
			w.spiralWiden = Math.Min(3, w.spiralWiden + 1);
			w.spiralIdle = Item.useTime + 12;
			float width = 1f + (w.spiralWiden - 1) * 0.6f;
			int dmg = (int)(damage * (1f + (w.spiralWiden - 1) * 0.15f));
			for (int side = -1; side <= 1; side += 2) {
				Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<HelixBullet>(), dmg, knockback, player.whoAmI, side, width);
			}
			return false;
		}

		public override Vector2? HoldoutOffset() => new Vector2(-6f, 0f);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.ChlorophyteBar, 12).AddIngredient<ArchiveFragment>(6).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Spiral Shot bullet: travels in a helix with its twin. ai[0] = +1 or -1 (which side of the helix).</summary>
	public class HelixBullet : ModProjectile
	{
		private const float Amplitude = 14f;
		private const float Frequency = 0.25f;

		public override string Texture => "NotOriginal/Content/Items/Weapons/Ranged/AstrolabeShot";

		public override void SetDefaults() {
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 240;
		}

		public override void AI() {
			Projectile.localAI[0]++;
			float t = Projectile.localAI[0];
			Vector2 perp = Projectile.velocity.SafeNormalize(Vector2.UnitX).RotatedBy(MathHelper.PiOver2);
			float delta = (float)(System.Math.Sin(t * Frequency) - System.Math.Sin((t - 1) * Frequency)) * Amplitude * Projectile.ai[0] * (Projectile.ai[1] > 0f ? Projectile.ai[1] : 1f);
			Projectile.position += perp * delta;
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		}

		public override Color? GetAlpha(Color lightColor) => Projectile.ai[0] > 0 ? new Color(160, 255, 170) : new Color(255, 200, 120);
	}
}
