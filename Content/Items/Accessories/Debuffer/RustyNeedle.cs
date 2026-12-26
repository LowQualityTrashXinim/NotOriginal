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
	/// <summary>Your weapon hits have a 30% chance to inflict 2 Bleed.</summary>
	public class RustyNeedle : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 1;

		protected override void Update(Player p) {
			if (Kit.Hurt(p)) Kit.Give(p, Stat.Crit, 6f);
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Chance(0.3f)) Kit.Afflict(p, target, Affliction.Bleed, 2, 1);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Lens, 3).AddIngredient(ItemID.VileMushroom, 5).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.Lens, 3).AddIngredient(ItemID.ViciousMushroom, 5).AddTile(TileID.Anvils).Register();
		}
	}
}
