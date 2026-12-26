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
	public class ToadstoolTea : StylePotion
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 1;
		protected override int Buff => ModContent.BuffType<ToadstoolTeaBuff>();
		protected override int Minutes => 6;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Blinkroot).AddIngredient(ItemID.Cactus, 3).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>Your weapon hits have a 25% chance to inflict 2 Toxin.</summary>
	public class ToadstoolTeaBuff : StylePotionBuff
	{
		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Chance(0.25f)) Kit.Afflict(p, target, Affliction.Toxin, 2, 1);
		}
	}
}
