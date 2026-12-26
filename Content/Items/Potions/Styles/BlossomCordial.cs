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
	public class BlossomCordial : StylePotion
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 3;
		protected override int Buff => ModContent.BuffType<BlossomCordialBuff>();
		protected override int Minutes => 6;

		public override void AddRecipes() {
			CreateRecipe(2).AddIngredient(ItemID.BottledWater, 2).AddIngredient(ItemID.Fireblossom).AddIngredient(ItemID.CrystalShard, 2).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>Every 2.2s, fires 8 petal bolts in every direction, dealing 28 damage each.</summary>
	public class BlossomCordialBuff : StylePotionBuff
	{
		protected override void Apply(Player p) {
			Kit.Give(p, Stat.Might, 0.06f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 2.2f, () => Kit.Ring(p, Kit.Power(p, 3, 0.55f, W5Style.Petal), 8));
		}
	}
}
