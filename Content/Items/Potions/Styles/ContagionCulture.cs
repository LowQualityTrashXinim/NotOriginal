using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.Potions.Styles
{
	public class ContagionCulture : StylePotion
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 3;
		protected override int Buff => ModContent.BuffType<ContagionCultureBuff>();
		protected override int Minutes => 6;

		public override void AddRecipes() {
			CreateRecipe(2).AddIngredient(ItemID.BottledWater, 2).AddIngredient(ItemID.Deathweed).AddIngredient(ItemID.SpiderFang).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>Killing an enemy spreads 60% of its afflictions to enemies within 14 tiles.</summary>
	public class ContagionCultureBuff : StylePotionBuff
	{
		public override void OnSlay(Player p, NPC target) {
			Kit.Spread(p, target, 14f, 0.6f);
		}
	}
}
