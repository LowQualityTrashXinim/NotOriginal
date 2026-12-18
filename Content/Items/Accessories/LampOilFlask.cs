using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Accessories
{
	public class LampOilFlask : W5Accessory
	{
		protected override int Rarity => ItemRarityID.LightRed;
		protected override int Value => Item.sellPrice(gold: 3);
		protected override void Set(Wave5Player w5) => w5.lampOil = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<SirenScale>(8).AddIngredient(ItemID.Gel, 30).AddIngredient(ItemID.Bottle).AddTile(TileID.Anvils).Register();
		}
	}
}
