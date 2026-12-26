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
	public class SwarmHoney : StylePotion
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 2;
		protected override int Buff => ModContent.BuffType<SwarmHoneyBuff>();
		protected override int Minutes => 6;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Blinkroot).AddIngredient(ItemID.Bone, 3).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>Every 4s, summons 2 brass spirits that hunt for 4s, dealing 14 damage.</summary>
	public class SwarmHoneyBuff : StylePotionBuff
	{
		public override void Late(Player p) {
			Kit.Every(p, this, 0, 4f, () => Kit.Spirits(p, Kit.Power(p, 2, 0.5f, W5Style.Brass), 2, 4f));
		}
	}
}
