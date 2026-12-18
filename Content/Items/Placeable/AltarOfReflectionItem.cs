using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Tiles;

namespace NotOriginal.Content.Items.Placeable
{
	public class AltarOfReflectionItem : ModItem
	{
		public override void SetDefaults() {
			Item.DefaultToPlaceableTile(ModContent.TileType<AltarOfReflection>());
			Item.width = 32;
			Item.height = 22;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.sellPrice(gold: 5);
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient(ItemID.LunarBar, 12)
				.AddIngredient<EchoCrystal>(15)
				.AddIngredient(ItemID.MagicMirror)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
			CreateRecipe()
				.AddIngredient(ItemID.LunarBar, 12)
				.AddIngredient<EchoCrystal>(15)
				.AddIngredient(ItemID.IceMirror)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}
}
