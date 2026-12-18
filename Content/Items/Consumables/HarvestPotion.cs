using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Consumables
{
	public class HarvestPotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<HarvestBuff>();
		protected override int Minutes => 8;
		protected override Color[] DrinkColors => new[] { new Color(255, 120, 140), new Color(220, 60, 90), new Color(150, 30, 60) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Daybloom).AddIngredient(ItemID.Mushroom).AddIngredient<Heartwood>().AddTile(TileID.Bottles).Register();
		}
	}

	public class HarvestBuff : PotionBuff
	{
		protected override void Apply(PotionPlayer potions, Player player) => potions.harvest = true;
	}
}
