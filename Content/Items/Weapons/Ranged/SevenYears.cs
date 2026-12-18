using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Ranged
{
	/// <summary>Shotgun; pellets that hit a wall shatter into seeking shards (see Wave5GlobalProjectile).</summary>
	public class SevenYears : W5Gun
	{
		public override void SetDefaults() {
			Gun(110, 32, AmmoID.Bullet, 10f, ItemRarityID.Purple, Item.sellPrice(gold: 25), SoundID.Item36, 56, 24);
			Item.knockBack = 5f;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			for (int i = 0; i < 6; i++) {
				Projectile.NewProjectile(source, position, velocity.RotatedByRandom(0.22f) * Main.rand.NextFloat(0.85f, 1.15f), type, damage, knockback, player.whoAmI);
			}
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<MirrorEssence>(14).AddIngredient(ItemID.LunarBar, 8).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
