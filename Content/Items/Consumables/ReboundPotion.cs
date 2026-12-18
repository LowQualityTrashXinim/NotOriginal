using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Consumables
{
	public class ReboundPotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<ReboundBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.Green;
		protected override Color[] DrinkColors => new[] { new Color(200, 200, 220), new Color(150, 150, 165), new Color(100, 100, 110) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Shiverthorn).AddIngredient<WispWax>().AddTile(TileID.Bottles).Register();
		}
	}

	public class ReboundBuff : W6PotionBuff
	{
		protected override void Apply(Wave6Player p) => p.rebound = true;
	}
}
