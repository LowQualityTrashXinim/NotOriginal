using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Accessories
{
	public class Gyroscope : ModAccessory
	{
		protected override int Rarity => ItemRarityID.Yellow;
		protected override int Value => Item.sellPrice(gold: 8);
		protected override void Apply(AccessoryPlayer acc, Player player) => acc.gyroscope = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BeetleHusk, 4).AddIngredient<StarlitPlume>(8).AddIngredient<EchoCrystal>(6).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
