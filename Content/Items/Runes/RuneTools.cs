using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Systems;
using NotOriginal.Content.Tiles;

namespace NotOriginal.Content.Items.Runes
{
	/// <summary>The base of every rune. Cut at the Rune Etcher.</summary>
	public class BlankRune : ModItem
	{
		public override void SetStaticDefaults() => Item.ResearchUnlockCount = 25;

		public override void SetDefaults() {
			Item.width = 22;
			Item.height = 22;
			Item.maxStack = Item.CommonMaxStack;
			Item.rare = ItemRarityID.White;
			Item.value = Item.sellPrice(copper: 50);
		}

		public override void AddRecipes() {
			CreateRecipe(3).AddIngredient(ItemID.StoneBlock, 15).AddIngredient(ItemID.FallenStar).AddTile<RuneEtcher>().Register();
		}
	}

	/// <summary>Right-click to take every rune out of the weapon in your selected hotbar slot. Not used up.</summary>
	public class RunebreakerChisel : ModItem
	{
		public override void SetDefaults() {
			Item.width = 26;
			Item.height = 26;
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.sellPrice(silver: 50);
		}

		public override bool CanRightClick() => true;
		public override bool ConsumeItem(Player player) => false;
		public override void RightClick(Player player) => RuneEtching.Strip(player);

		public override void AddRecipes() {
			CreateRecipe().AddRecipeGroup(RecipeGroupID.IronBar, 4).AddRecipeGroup(RecipeGroupID.Wood, 3).AddTile<RuneEtcher>().Register();
		}
	}

	public class RuneEtcherItem : ModItem
	{
		public override void SetDefaults() {
			Item.DefaultToPlaceableTile(ModContent.TileType<RuneEtcher>());
			Item.width = 32;
			Item.height = 22;
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.sellPrice(silver: 40);
		}

		public override void AddRecipes() {
			CreateRecipe().AddRecipeGroup(RecipeGroupID.Wood, 12).AddIngredient(ItemID.StoneBlock, 20).AddIngredient(ItemID.FallenStar, 3).AddTile(TileID.Anvils).Register();
		}
	}
}
