using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Consumables
{
	public class GuardPotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<GuardBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.Orange;
		protected override Color[] DrinkColors => new[] { new Color(150, 160, 180), new Color(112, 120, 135), new Color(75, 80, 90) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Daybloom).AddIngredient<Thornhide>().AddTile(TileID.Bottles).Register();
		}
	}

	public class GuardBuff : W6PotionBuff
	{
		protected override void Apply(Wave6Player p) => p.guard = true;
	}
}
