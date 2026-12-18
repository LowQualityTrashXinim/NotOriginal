using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Accessories
{
	public class EchoLedger : ModAccessory
	{
		protected override int Rarity => ItemRarityID.Red;
		protected override int Value => Item.sellPrice(gold: 12);
		protected override void Apply(AccessoryPlayer acc, Player player) => acc.echoLedger = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.LunarBar, 8).AddIngredient<ArchiveFragment>(10).AddIngredient<EchoCrystal>(10).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
