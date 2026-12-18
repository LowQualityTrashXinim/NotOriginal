using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Accessories
{
	public class PressureValve : ModAccessory
	{
		protected override int Rarity => ItemRarityID.Pink;
		protected override int Value => Item.sellPrice(gold: 4);
		protected override void Apply(AccessoryPlayer acc, Player player) => acc.pressureValve = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.HallowedBar, 8).AddIngredient(ItemID.SoulofMight, 5).AddIngredient<EmberBronze>(6).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
