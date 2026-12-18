using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Accessories
{
	public class VigilOfTwo : W6Accessory
	{
		protected override int Rarity => ItemRarityID.Purple;
		protected override int Value => Item.sellPrice(gold: 20);
		protected override void Set(Wave6Player w6, Wave5Player w5, AccessoryPlayer acc, Player player) { w5.watcherEye = w5.twinSoul = true; w6.vigil = true; }

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<WatchersEye>().AddIngredient<TwinSoul>().AddIngredient<MirrorEssence>(5).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
