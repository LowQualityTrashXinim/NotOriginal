using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Accessories
{
	public class BoneRattle : W5Accessory
	{
		protected override int Rarity => ItemRarityID.Orange;
		protected override int Value => Item.sellPrice(gold: 2);
		protected override void Set(Wave5Player w5) => w5.boneRattle = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<EmberBronze>(6).AddIngredient(ItemID.Bone, 30).AddTile(TileID.Anvils).Register();
		}
	}
}
