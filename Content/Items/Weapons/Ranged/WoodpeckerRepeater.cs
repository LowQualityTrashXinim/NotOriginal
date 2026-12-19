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
	/// <summary>3-arrow bursts; consecutive hits on one target add +2 damage each (up to +10).</summary>
	public class WoodpeckerRepeater : W5Gun
	{
		public override void SetDefaults() {
			Gun(8, 4, AmmoID.Arrow, 9f, ItemRarityID.Blue, Item.sellPrice(silver: 50), SoundID.Item5, 22, 40);
			Item.useAnimation = 12;
			Item.reuseDelay = 20;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<WatchersIris>(6).AddIngredient<Heartwood>(6).AddRecipeGroup(RecipeGroupID.IronBar, 4).AddTile(TileID.Anvils).Register();
		}
	}
}
