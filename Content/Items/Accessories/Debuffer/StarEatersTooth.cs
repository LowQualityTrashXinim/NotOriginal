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
	/// <summary>Hitting an enemy with 20 or more affliction stacks spreads 50% of its afflictions to enemies within 16 tiles and detonates its afflictions, dealing 100% of their remaining damage at once (CD: 4s).</summary>
	public class StarEatersTooth : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 5;

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Stacks(target) >= 20 && Kit.Ready(p, this, 0, 4f)) { Kit.Spread(p, target, 16f, 0.5f); Kit.Detonate(p, target, 1f); }
			if (Kit.Chance(0.3f)) Kit.Afflict(p, target, Affliction.Hex, 3, 5);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.FragmentNebula, 10).AddIngredient(ItemID.SoulofFright, 6).AddIngredient(ItemID.LunarBar, 5).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
