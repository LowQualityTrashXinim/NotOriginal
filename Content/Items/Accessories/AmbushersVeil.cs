using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Accessories
{
	public class AmbushersVeil : ModAccessory
	{
		protected override int Rarity => ItemRarityID.Green;
		protected override int Value => Item.sellPrice(gold: 1);
		protected override void Apply(AccessoryPlayer acc, Player player) => acc.ambushVeil = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<MirageSilk>(10).AddIngredient(ItemID.Silk, 5).AddTile(TileID.Loom).Register();
		}
	}
}
