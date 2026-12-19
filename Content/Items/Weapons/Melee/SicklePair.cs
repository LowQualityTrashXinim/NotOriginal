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

namespace NotOriginal.Content.Items.Weapons.Melee
{
	/// <summary>Every other swing throws a returning sickle.</summary>
	public class SicklePair : ModItem
	{
		private bool throwNext;

		public override void SetDefaults() {
			Item.width = 36;
			Item.height = 36;
			Item.damage = 24;
			Item.DamageType = DamageClass.Melee;
			Item.useTime = 20;
			Item.useAnimation = 20;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.knockBack = 3.5f;
			Item.value = Item.sellPrice(silver: 50);
			Item.rare = ItemRarityID.Green;
			Item.UseSound = SoundID.Item1;
			Item.autoReuse = true;
			Item.shoot = ModContent.ProjectileType<ThrownSickle>();
			Item.shootSpeed = 10f;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			throwNext = !throwNext;
			if (!throwNext) {
				return false;
			}
			// Every third throw, with both sickles in hand, sends them out together in a crossing X.
			Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
			if (++w.sickleThrows % 3 == 0 && player.ownedProjectileCounts[type] == 0) {
				for (int k = -1; k <= 1; k += 2) {
					Projectile.NewProjectile(source, position, velocity.RotatedBy(k * 0.35f), type, (int)(damage * 1.2f), knockback, player.whoAmI);
				}
				SoundEngine.PlaySound(SoundID.Item71 with { Pitch = 0.5f }, player.Center);
				return false;
			}
			return player.ownedProjectileCounts[type] < 2;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<ShadowAntler>(6).AddRecipeGroup(RecipeGroupID.IronBar, 6).AddTile(TileID.Anvils).Register();
		}
	}

	/// <summary>Sickle Pair's thrown sickle: a boomerang.</summary>
	public class ThrownSickle : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.CloneDefaults(ProjectileID.WoodenBoomerang);
			AIType = ProjectileID.WoodenBoomerang;
			Projectile.width = 22;
			Projectile.height = 22;
		}
	}
}
