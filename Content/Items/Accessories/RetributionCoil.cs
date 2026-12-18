using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Accessories
{
	public class RetributionCoil : W5Accessory
	{
		protected override int Rarity => ItemRarityID.Pink;
		protected override int Value => Item.sellPrice(gold: 4);
		protected override void Set(Wave5Player w5) => w5.retribution = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<EchoCrystal>(12).AddIngredient(ItemID.Wire, 20).AddIngredient(ItemID.SoulofMight, 4).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
