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
	public class VenomConcentrate : StylePotion
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 4;
		protected override int Buff => ModContent.BuffType<VenomConcentrateBuff>();
		protected override int Minutes => 6;

		public override void AddRecipes() {
			CreateRecipe(2).AddIngredient(ItemID.BottledWater, 2).AddIngredient(ItemID.Waterleaf).AddIngredient(ItemID.VialofVenom).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>Your weapon hits have a 40% chance to inflict 4 Toxin.</summary>
	public class VenomConcentrateBuff : StylePotionBuff
	{
		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Chance(0.4f)) Kit.Afflict(p, target, Affliction.Toxin, 4, 4);
		}

		public override void OnSlay(Player p, NPC target) {
			Kit.Miasma(p, 10f, Affliction.Toxin, 3, 4);
		}
	}
}
