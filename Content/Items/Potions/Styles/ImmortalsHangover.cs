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
	public class ImmortalsHangover : StylePotion
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 5;
		protected override int Buff => ModContent.BuffType<ImmortalsHangoverBuff>();
		protected override int Minutes => 6;

		public override void AddRecipes() {
			CreateRecipe(4).AddIngredient(ItemID.BottledWater, 4).AddIngredient(ItemID.Waterleaf).AddIngredient(ItemID.FragmentSolar).AddIngredient(ItemID.Shiverthorn).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>Survives a killing blow with 35% life (CD: 180s, shared by everything that does this).</summary>
	public class ImmortalsHangoverBuff : StylePotionBuff
	{
		protected override void Apply(Player p) {
			Kit.Give(p, Stat.Resist, 0.012f * Kit.Missing(p));
		}

		public override bool PreKill(Player p) {
			if (Kit.LastStand(p, 0.35f, 180f)) { return false; }
			return true;
		}
	}
}
