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
	/// <summary>Banshee's Locket, made from the Widow's Locket: everything it does, stronger, and more.</summary>
	public class BansheesLocket : WidowsLocket
	{
		protected override int Tier => 3;

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Chance(0.25f)) Kit.Afflict(p, target, Affliction.Hex, 3, 3);
		}

		public override void OnSlay(Player p, NPC target) {
			Kit.Miasma(p, 9f, Affliction.Hex, 2, 3);
		}

		public override void ModifyHurt(Player p, ref Player.HurtModifiers m) {
			if (Kit.Attacker(m.DamageSource) is NPC n && Kit.Stacks(n) > 0) m.FinalDamage *= 0.94f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<WidowsLocket>().AddIngredient(ItemID.DarkShard).AddIngredient(ItemID.CursedFlame, 10).AddTile(TileID.MythrilAnvil).Register();
			CreateRecipe().AddIngredient<WidowsLocket>().AddIngredient(ItemID.DarkShard).AddIngredient(ItemID.Ichor, 10).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
