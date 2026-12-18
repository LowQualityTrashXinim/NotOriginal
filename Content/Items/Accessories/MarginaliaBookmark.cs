using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Accessories
{
	public class MarginaliaBookmark : ModAccessory
	{
		protected override int Rarity => ItemRarityID.Yellow;
		protected override int Value => Item.sellPrice(gold: 6);
		protected override void Apply(AccessoryPlayer acc, Player player) => acc.marginalia = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<ArchiveFragment>(10).AddIngredient(ItemID.Book).AddTile(TileID.Bookcases).Register();
		}
	}
}
