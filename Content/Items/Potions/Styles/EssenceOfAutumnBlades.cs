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
	public class EssenceOfAutumnBlades : StylePotion
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 5;
		protected override int Buff => ModContent.BuffType<EssenceOfAutumnBladesBuff>();
		protected override int Minutes => 8;

		public override void AddRecipes() {
			CreateRecipe(4).AddIngredient(ItemID.BottledWater, 4).AddIngredient(ItemID.Shiverthorn).AddIngredient(ItemID.FragmentSolar).AddIngredient(ItemID.Blinkroot).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>5 steel orbs circle you at 9 tiles, dealing 102 damage, inflicting 1 Bleed.</summary>
	public class EssenceOfAutumnBladesBuff : StylePotionBuff
	{
		protected override void Apply(Player p) {
			Kit.Give(p, Stat.Reach, 0.15f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 3f, () => Kit.Orbit(p, Kit.Power(p, 5, 0.6f, W5Style.Steel, Affliction.Bleed, 1), 5, 9f));
		}
	}
}
