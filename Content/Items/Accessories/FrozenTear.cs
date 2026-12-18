using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Accessories
{
	public class FrozenTear : W5Accessory
	{
		protected override int Rarity => ItemRarityID.Pink;
		protected override int Value => Item.sellPrice(gold: 4);
		protected override void Set(Wave5Player w5) => w5.frozenTear = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<RimeShard>(12).AddIngredient(ItemID.SoulofFright, 4).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
