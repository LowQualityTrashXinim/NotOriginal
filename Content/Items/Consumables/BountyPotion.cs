using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Consumables
{
	public class BountyPotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<BountyBuff>();
		protected override int Minutes => 8;
		protected override int Rarity => ItemRarityID.Orange;
		protected override Color[] DrinkColors => new[] { new Color(255, 220, 90), new Color(220, 170, 40), new Color(150, 100, 20) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Deathweed).AddIngredient(ItemID.GoldOre).AddIngredient<EmberBronze>().AddTile(TileID.Bottles).Register();
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Deathweed).AddIngredient(ItemID.PlatinumOre).AddIngredient<EmberBronze>().AddTile(TileID.Bottles).Register();
		}
	}

	public class BountyBuff : PotionBuff
	{
		protected override void Apply(PotionPlayer potions, Player player) => potions.bounty = true;
	}
}
