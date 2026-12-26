using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.Accessories.Debuffer
{
	/// <summary>Your weapon hits have a 25% chance to inflict 2 Frost.</summary>
	public class ChilblainMitts : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 1;

		public override void Late(Player p) {
			if (Kit.Walked(p, this, 0, 20f)) Kit.Miasma(p, 6f, Affliction.Frost, 1, 1);
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Chance(0.25f)) Kit.Afflict(p, target, Affliction.Frost, 2, 1);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Shiverthorn, 4).AddIngredient(ItemID.Bottle).AddTile(TileID.Anvils).Register();
		}
	}
}
