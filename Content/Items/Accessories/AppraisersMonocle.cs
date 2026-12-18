using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Accessories
{
	public class AppraisersMonocle : ModAccessory
	{
		protected override int Rarity => ItemRarityID.Pink;
		protected override int Value => Item.sellPrice(gold: 4);
		protected override void Apply(AccessoryPlayer acc, Player player) => acc.appraiserMonocle = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<EchoCrystal>(8).AddIngredient(ItemID.Lens).AddRecipeGroup(RecipeGroupID.IronBar, 4).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
