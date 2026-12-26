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
	/// <summary>Your weapon hits have a 50% chance to inflict 4 Bleed.</summary>
	public class HeartFullOfKnives : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 5;

		public override void ModifyHit(Player p, NPC target, ref NPC.HitModifiers m, Projectile proj) {
			m.SourceDamage += Math.Min(0.3f, 0.008f * Kit.Stacks(target));
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Chance(0.5f)) Kit.Afflict(p, target, Affliction.Bleed, 4, 5);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.FragmentSolar, 10).AddIngredient(ItemID.HallowedBar, 8).AddIngredient(ItemID.LunarBar, 10).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
