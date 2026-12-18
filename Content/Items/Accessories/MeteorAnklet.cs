using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Accessories
{
	public class MeteorAnklet : W5Accessory
	{
		protected override int Rarity => ItemRarityID.Yellow;
		protected override int Value => Item.sellPrice(gold: 8);
		protected override void Set(Wave5Player w5) => w5.meteorAnklet = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<StarlitPlume>(10).AddIngredient(ItemID.MeteoriteBar, 8).AddIngredient(ItemID.BeetleHusk, 3).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
