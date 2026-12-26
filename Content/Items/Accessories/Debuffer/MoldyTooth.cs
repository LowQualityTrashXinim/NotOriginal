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
	/// <summary>Your weapon hits have a 20% chance to inflict 2 Rot.</summary>
	public class MoldyTooth : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 1;

		public override void ModifyHit(Player p, NPC target, ref NPC.HitModifiers m, Projectile proj) {
			m.SourceDamage += Math.Min(0.08f, 0.005f * Kit.Stacks(target));
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Chance(0.2f)) Kit.Afflict(p, target, Affliction.Rot, 2, 1);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.CopperBar, 8).AddIngredient(ItemID.GlowingMushroom, 15).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.TinBar, 8).AddIngredient(ItemID.GlowingMushroom, 15).AddTile(TileID.Anvils).Register();
		}
	}
}
