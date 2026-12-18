using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Consumables
{
	public class SpitePotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<SpiteBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.Lime;
		protected override Color[] DrinkColors => new[] { new Color(120, 20, 60), new Color(90, 15, 45), new Color(60, 10, 30) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Deathweed).AddIngredient<BloomCore>().AddTile(TileID.Bottles).Register();
		}
	}

	public class SpiteBuff : W6PotionBuff
	{
		protected override void Apply(Wave6Player p) => p.spite = true;
	}
}
