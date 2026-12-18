using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Accessories
{
	public class RefractingLens : ModAccessory
	{
		protected override int Rarity => ItemRarityID.LightRed;
		protected override int Value => Item.sellPrice(gold: 3);
		protected override void Apply(AccessoryPlayer acc, Player player) => acc.refractingLens = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PrismShard>(12).AddIngredient(ItemID.Lens, 2).AddTile(TileID.Anvils).Register();
		}
	}
}
