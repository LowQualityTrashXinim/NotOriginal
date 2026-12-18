using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Accessories
{
	public class ErrataSlip : W5Accessory
	{
		protected override int Rarity => ItemRarityID.Lime;
		protected override int Value => Item.sellPrice(gold: 6);
		protected override void Set(Wave5Player w5) => w5.errata = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<ArchiveFragment>(12).AddIngredient(ItemID.Book).AddTile(TileID.Bookcases).Register();
		}
	}
}
