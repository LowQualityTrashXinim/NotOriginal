using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Accessories
{
	public class SirensLullaby : ModAccessory
	{
		protected override int Rarity => ItemRarityID.LightRed;
		protected override int Value => Item.sellPrice(gold: 3);
		protected override void Apply(AccessoryPlayer acc, Player player) => acc.sirensLullaby = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<SirenScale>(12).AddIngredient(ItemID.Seashell, 2).AddTile(TileID.Anvils).Register();
		}
	}
}
