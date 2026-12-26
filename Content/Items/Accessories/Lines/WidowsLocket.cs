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
	/// <summary>Widow's Locket, made from the Mourning Locket: everything it does, stronger, and more.</summary>
	public class WidowsLocket : MourningLocket
	{
		protected override int Tier => 2;

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Chance(0.22f)) Kit.Afflict(p, target, Affliction.Hex, 2, 2);
		}

		public override void ModifyHurt(Player p, ref Player.HurtModifiers m) {
			if (Kit.Attacker(m.DamageSource) is NPC n && Kit.Stacks(n) > 0) m.FinalDamage *= 0.96f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<MourningLocket>().AddIngredient(ItemID.Obsidian, 20).AddIngredient(ItemID.Stinger, 5).AddTile(TileID.Anvils).Register();
		}
	}
}
