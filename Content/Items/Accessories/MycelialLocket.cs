using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Accessories
{
	public class MycelialLocket : ModAccessory
	{
		protected override int Rarity => ItemRarityID.Green;
		protected override int Value => Item.sellPrice(gold: 1);
		protected override void Apply(AccessoryPlayer acc, Player player) => acc.mycelialLocket = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<GlowcapFiber>(10).AddIngredient(ItemID.GlowingMushroom, 10).AddIngredient(ItemID.Chain).AddTile(TileID.Anvils).Register();
		}
	}
}
