using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Accessories
{
	public class MimicsMask : W5Accessory
	{
		protected override int Rarity => ItemRarityID.Purple;
		protected override int Value => Item.sellPrice(gold: 20);
		protected override void Set(Wave5Player w5) => w5.mimicMask = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<MirrorEssence>(12).AddIngredient(ItemID.LunarBar, 6).AddIngredient(ItemID.SoulofNight, 10).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
