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
	/// <summary>Locket of the Unwept, made from the Locket of the Drowned Bride: everything it does, stronger, and more.</summary>
	public class LocketOfTheUnwept : LocketOfTheDrownedBride
	{
		protected override int Tier => 5;

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 6f, () => Kit.DetonateAll(p, 40f, 1f));
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Chance(0.35f)) Kit.Afflict(p, target, Affliction.Hex, 5, 5);
		}

		public override void OnSlay(Player p, NPC target) {
			Kit.Miasma(p, 15f, Affliction.Hex, 4, 5);
		}

		public override void ModifyHurt(Player p, ref Player.HurtModifiers m) {
			if (Kit.Attacker(m.DamageSource) is NPC n && Kit.Stacks(n) > 0) m.FinalDamage *= 0.87f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<LocketOfTheDrownedBride>().AddIngredient(ItemID.FragmentNebula, 10).AddIngredient(ItemID.ShroomiteBar, 8).AddIngredient(ItemID.LunarBar, 10).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
