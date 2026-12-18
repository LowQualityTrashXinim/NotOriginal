using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Accessories
{
	public class CometTail : ModAccessory
	{
		protected override int Rarity => ItemRarityID.Yellow;
		protected override int Value => Item.sellPrice(gold: 8);
		protected override void Apply(AccessoryPlayer acc, Player player) => acc.cometTail = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<StarlitPlume>(12).AddIngredient(ItemID.FallenStar, 10).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
