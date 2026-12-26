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
	/// <summary>Your weapon hits have a 25% chance to inflict 2 Burn.</summary>
	public class SmolderingCoal : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 1;

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Chance(0.25f)) Kit.Afflict(p, target, Affliction.Burn, 2, 1);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Fireblossom, 3).AddIngredient(ItemID.Cobweb, 20).AddTile(TileID.Anvils).Register();
		}
	}
}
