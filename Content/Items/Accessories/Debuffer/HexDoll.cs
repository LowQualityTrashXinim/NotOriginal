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
	/// <summary>Your weapon hits have a 20% chance to inflict 2 Hex.</summary>
	public class HexDoll : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 1;

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Chance(0.2f)) Kit.Afflict(p, target, Affliction.Hex, 2, 1);
		}

		public override void OnSlay(Player p, NPC target) {
			Kit.Miasma(p, 6f, Affliction.Hex, 1, 1);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Amethyst, 6).AddIngredient(ItemID.VileMushroom, 5).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.Amethyst, 6).AddIngredient(ItemID.ViciousMushroom, 5).AddTile(TileID.Anvils).Register();
		}
	}
}
