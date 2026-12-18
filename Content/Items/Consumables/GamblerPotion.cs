using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Consumables
{
	public class GamblerPotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<GamblerBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.Green;
		protected override Color[] DrinkColors => new[] { new Color(230, 200, 90), new Color(172, 150, 67), new Color(115, 100, 45) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Waterleaf).AddIngredient<MirageSilk>().AddTile(TileID.Bottles).Register();
		}
	}

	public class GamblerBuff : W6PotionBuff
	{
		protected override void Apply(Wave6Player p) => p.gambler = true;
	}
}
