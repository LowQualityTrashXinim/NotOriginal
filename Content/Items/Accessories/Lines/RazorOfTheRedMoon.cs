using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.Accessories.Lines
{
	/// <summary>Razor of the Red Moon, made from the Headsman's Razor: everything it does, stronger, and more.</summary>
	public class RazorOfTheRedMoon : HeadsmansRazor
	{
		protected override int Tier => 5;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Crit, 8f);
		}

		public override void ModifyHit(Player p, NPC target, ref NPC.HitModifiers m, Projectile proj) {
			m.SourceDamage += Math.Min(0.25f, 0.008f * Kit.Stacks(target));
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Chance(0.4f)) Kit.Afflict(p, target, Affliction.Bleed, 5, 5);
			if (hit.Crit && Kit.Ready(p, this, 0, 3f)) Kit.Detonate(p, target, 0.5f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<HeadsmansRazor>().AddIngredient(ItemID.FragmentSolar, 10).AddIngredient(ItemID.TurtleShell).AddIngredient(ItemID.LunarBar, 8).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
