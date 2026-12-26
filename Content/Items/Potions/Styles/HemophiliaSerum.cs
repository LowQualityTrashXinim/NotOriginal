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
	public class HemophiliaSerum : StylePotion
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 4;
		protected override int Buff => ModContent.BuffType<HemophiliaSerumBuff>();
		protected override int Minutes => 6;

		public override void AddRecipes() {
			CreateRecipe(2).AddIngredient(ItemID.BottledWater, 2).AddIngredient(ItemID.Shiverthorn).AddIngredient(ItemID.LunarTabletFragment).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>Your weapon hits have a 35% chance to inflict 3 Bleed.</summary>
	public class HemophiliaSerumBuff : StylePotionBuff
	{
		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Chance(0.35f)) Kit.Afflict(p, target, Affliction.Bleed, 3, 4);
			if (hit.Crit && Kit.Ready(p, this, 0, 0.5f)) Kit.Afflict(p, target, Affliction.Bleed, 3, 4);
		}
	}
}
