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
	/// <summary>Locket of the Drowned Bride, made from the Banshee's Locket: everything it does, stronger, and more.</summary>
	public class LocketOfTheDrownedBride : BansheesLocket
	{
		protected override int Tier => 4;

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Chance(0.3f)) Kit.Afflict(p, target, Affliction.Hex, 3, 4);
		}

		public override void OnSlay(Player p, NPC target) {
			Kit.Miasma(p, 11f, Affliction.Hex, 3, 4);
		}

		public override void ModifyHurt(Player p, ref Player.HurtModifiers m) {
			if (Kit.Attacker(m.DamageSource) is NPC n && Kit.Stacks(n) > 0) m.FinalDamage *= 0.91f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BansheesLocket>().AddIngredient(ItemID.Ectoplasm, 6).AddIngredient(ItemID.ChlorophyteBar, 6).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
