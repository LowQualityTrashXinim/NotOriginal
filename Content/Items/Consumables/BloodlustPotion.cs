using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Consumables
{
	public class BloodlustPotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<BloodlustBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.Lime;
		protected override Color[] DrinkColors => new[] { new Color(200, 20, 40), new Color(150, 15, 30), new Color(100, 10, 20) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Deathweed).AddIngredient<BloomCore>().AddTile(TileID.Bottles).Register();
		}
	}

	public class BloodlustBuff : W6PotionBuff
	{
		protected override void Apply(Wave6Player p) => p.bloodlust = true;
	}
}
