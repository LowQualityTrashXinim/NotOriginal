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
	public class PlasmaFeverShot : StylePotion
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 5;
		protected override int Buff => ModContent.BuffType<PlasmaFeverShotBuff>();
		protected override int Minutes => 8;

		public override void AddRecipes() {
			CreateRecipe(4).AddIngredient(ItemID.BottledWater, 4).AddIngredient(ItemID.Blinkroot).AddIngredient(ItemID.FragmentSolar).AddIngredient(ItemID.Fireblossom).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>Your weapon hits have a 40% chance to inflict 4 Burn.</summary>
	public class PlasmaFeverShotBuff : StylePotionBuff
	{
		protected override void Apply(Player p) {
			Kit.Give(p, Stat.Potency, 0.15f);
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Chance(0.4f)) Kit.Afflict(p, target, Affliction.Burn, 4, 5);
		}
	}
}
