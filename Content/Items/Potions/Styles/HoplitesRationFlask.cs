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
	public class HoplitesRationFlask : StylePotion
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 3;
		protected override int Buff => ModContent.BuffType<HoplitesRationFlaskBuff>();
		protected override int Minutes => 8;

		public override void AddRecipes() {
			CreateRecipe(2).AddIngredient(ItemID.BottledWater, 2).AddIngredient(ItemID.Moonglow).AddIngredient(ItemID.CursedFlame).AddTile(TileID.Bottles).Register();
			CreateRecipe(2).AddIngredient(ItemID.BottledWater, 2).AddIngredient(ItemID.Moonglow).AddIngredient(ItemID.Ichor).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>Every 5th weapon hit gives you +8 defense for 4s.</summary>
	public class HoplitesRationFlaskBuff : StylePotionBuff
	{
		protected override void Apply(Player p) {
			Kit.Give(p, Stat.Damage, 0.008f * (Kit.Style(p).defense / 10));
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Nth(p, this, 0, 5)) Kit.Boost(p, Stat.Defense, 8f, 4f);
		}
	}
}
