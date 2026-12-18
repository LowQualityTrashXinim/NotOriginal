using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Consumables
{
	public class AfterimagePotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<AfterimageBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.LightRed;
		protected override Color[] DrinkColors => new[] { new Color(240, 220, 255), new Color(190, 160, 240), new Color(120, 90, 190) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Shiverthorn).AddIngredient<PrismShard>().AddTile(TileID.Bottles).Register();
		}
	}

	public class AfterimageBuff : PotionBuff
	{
		protected override void Apply(PotionPlayer potions, Player player) => potions.afterimage = true;
	}
}
