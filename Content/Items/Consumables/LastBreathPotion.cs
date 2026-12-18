using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Consumables
{
	public class LastBreathPotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<LastBreathBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.Orange;
		protected override Color[] DrinkColors => new[] { new Color(255, 90, 40), new Color(191, 67, 30), new Color(127, 45, 20) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Fireblossom).AddIngredient<EmberBronze>().AddTile(TileID.Bottles).Register();
		}
	}

	public class LastBreathBuff : W6PotionBuff
	{
		protected override void Apply(Wave6Player p) => p.lastBreath = true;
	}
}
