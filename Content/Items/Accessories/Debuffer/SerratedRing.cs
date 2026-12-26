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
	/// <summary>Your weapon hits have a 35% chance to inflict 2 Bleed.</summary>
	public class SerratedRing : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 2;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Crit, 3f);
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Chance(0.35f)) Kit.Afflict(p, target, Affliction.Bleed, 2, 2);
			if (Kit.Nth(p, this, 0, 10)) Kit.Ring(p, Kit.Power(p, 2, 0.6f, W5Style.Steel, Affliction.Bleed, 1), 6);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.DemoniteBar, 8).AddIngredient(ItemID.Stinger, 5).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.CrimtaneBar, 8).AddIngredient(ItemID.Stinger, 5).AddTile(TileID.Anvils).Register();
		}
	}
}
