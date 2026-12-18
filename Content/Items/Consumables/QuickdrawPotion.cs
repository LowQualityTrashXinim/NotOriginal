using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Consumables
{
	public class QuickdrawPotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<QuickdrawBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.LightRed;
		protected override Color[] DrinkColors => new[] { new Color(230, 230, 240), new Color(172, 172, 180), new Color(115, 115, 120) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Blinkroot).AddIngredient<ValorShard>().AddTile(TileID.Bottles).Register();
		}
	}

	public class QuickdrawBuff : W6PotionBuff
	{
		protected override void Apply(Wave6Player p) => p.quickdraw = true;
	}
}
