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
	/// <summary>Your weapon hits have a 30% chance to inflict 4 Toxin.</summary>
	public class VenomousHeartroot : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 4;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Potency, 0.15f);
			Kit.Give(p, Stat.Stacks, 3f);
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Chance(0.3f)) Kit.Afflict(p, target, Affliction.Toxin, 4, 4);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.ChlorophyteBar, 8).AddIngredient(ItemID.VialofVenom, 10).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
