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
	/// <summary>Your weapon hits have a 35% chance to inflict 3 Rot.</summary>
	public class IchorPhial : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 3;

		public override void ModifyHit(Player p, NPC target, ref NPC.HitModifiers m, Projectile proj) {
			m.SourceDamage += Math.Min(0.15f, 0.006f * Kit.Stacks(target));
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Chance(0.35f)) Kit.Afflict(p, target, Affliction.Rot, 3, 3);
			if (hit.Crit && Kit.Ready(p, this, 0, 1f)) Kit.Afflict(p, target, Affliction.Rot, 2, 3);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.MythrilBar, 10).AddIngredient(ItemID.SoulofNight, 6).AddTile(TileID.MythrilAnvil).Register();
			CreateRecipe().AddIngredient(ItemID.OrichalcumBar, 10).AddIngredient(ItemID.SoulofNight, 6).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
