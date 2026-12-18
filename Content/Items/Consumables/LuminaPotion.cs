using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Consumables
{
	public class LuminaPotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<LuminaBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.Blue;
		protected override Color[] DrinkColors => new[] { new Color(255, 250, 200), new Color(191, 187, 150), new Color(127, 125, 100) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Daybloom).AddIngredient<WispWax>().AddTile(TileID.Bottles).Register();
		}
	}

	public class LuminaBuff : W6PotionBuff
	{
		protected override void Apply(Wave6Player p) => p.lumina = true;
	}
}
