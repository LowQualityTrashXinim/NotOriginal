using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Accessories
{
	public class WatchersEye : W5Accessory
	{
		protected override int Rarity => ItemRarityID.Yellow;
		protected override int Value => Item.sellPrice(gold: 8);
		protected override void Set(Wave5Player w5) => w5.watcherEye = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<StarlitPlume>(10).AddIngredient(ItemID.Lens, 5).AddIngredient(ItemID.LihzahrdPowerCell).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
