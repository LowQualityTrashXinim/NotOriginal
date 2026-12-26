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
	/// <summary>Every 4th weapon hit inflicts 4 Bleed.</summary>
	public class BloodlettersQuill : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 2;

		public override void ModifyHit(Player p, NPC target, ref NPC.HitModifiers m, Projectile proj) {
			m.SourceDamage += Math.Min(0.1f, 0.005f * Kit.Stacks(target));
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Nth(p, this, 0, 4)) Kit.Afflict(p, target, Affliction.Bleed, 4, 2);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.ShadowScale, 6).AddIngredient(ItemID.Bone, 15).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.TissueSample, 6).AddIngredient(ItemID.Bone, 15).AddTile(TileID.Anvils).Register();
		}
	}
}
