using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Accessories
{
	public class Thornheart : ModAccessory
	{
		protected override int Rarity => ItemRarityID.Lime;
		protected override int Value => Item.sellPrice(gold: 6);
		protected override void Apply(AccessoryPlayer acc, Player player) => acc.thornheart = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.ChlorophyteBar, 8).AddIngredient(ItemID.LifeFruit).AddIngredient<Heartwood>(10).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
