using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Consumables
{
	public class StaticPotion : ModPotion
	{
		protected override int Buff => ModContent.BuffType<StaticBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.Green;
		protected override Color[] DrinkColors => new[] { new Color(140, 230, 255), new Color(105, 172, 191), new Color(70, 115, 127) };

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Blinkroot).AddIngredient<GlowcapFiber>().AddTile(TileID.Bottles).Register();
		}
	}

	public class StaticBuff : W6PotionBuff
	{
		protected override void Apply(Wave6Player p) => p.staticCharge = true;
	}
}
