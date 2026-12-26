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
	public class PrismaticPunch : StylePotion
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 3;
		protected override int Buff => ModContent.BuffType<PrismaticPunchBuff>();
		protected override int Minutes => 6;

		public override void AddRecipes() {
			CreateRecipe(2).AddIngredient(ItemID.BottledWater, 2).AddIngredient(ItemID.Moonglow).AddIngredient(ItemID.SpiderFang).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>Every 2s, bursts into 6 light rays 14 tiles long, dealing 31 damage each.</summary>
	public class PrismaticPunchBuff : StylePotionBuff
	{
		public override void Late(Player p) {
			Kit.Every(p, this, 0, 2f, () => Kit.Star(p, Kit.Power(p, 3, 0.6f, W5Style.Light), 6, 14f));
		}
	}
}
