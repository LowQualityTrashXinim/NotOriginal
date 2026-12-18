using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Consumables
{
	public class SecondWindPotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<SecondWindBuff>();
		protected override int Minutes => 8;
		protected override int Rarity => ItemRarityID.Green;
		protected override Color[] DrinkColors => new[] { new Color(200, 255, 210), new Color(120, 220, 150), new Color(60, 150, 90) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Daybloom).AddIngredient(ItemID.Cloud, 5).AddIngredient<MirageSilk>().AddTile(TileID.Bottles).Register();
		}
	}

	public class SecondWindBuff : PotionBuff
	{
		protected override void Apply(PotionPlayer potions, Player player) => potions.secondWind = true;
	}
}
