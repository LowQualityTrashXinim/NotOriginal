using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Consumables
{
	public class KindredPotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<KindredBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.Blue;
		protected override Color[] DrinkColors => new[] { new Color(120, 200, 120), new Color(90, 150, 90), new Color(60, 100, 60) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Daybloom).AddIngredient<Heartwood>().AddTile(TileID.Bottles).Register();
		}
	}

	public class KindredBuff : W6PotionBuff
	{
		protected override void Apply(Wave6Player p) => p.kindred = true;
	}
}
