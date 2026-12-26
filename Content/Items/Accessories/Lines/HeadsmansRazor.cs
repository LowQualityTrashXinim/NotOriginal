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
	/// <summary>Headsman's Razor, made from the Surgeon's Razor: everything it does, stronger, and more.</summary>
	public class HeadsmansRazor : SurgeonsRazor
	{
		protected override int Tier => 4;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Crit, 4f);
		}

		public override void ModifyHit(Player p, NPC target, ref NPC.HitModifiers m, Projectile proj) {
			m.SourceDamage += Math.Min(0.15f, 0.006f * Kit.Stacks(target));
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Chance(0.35f)) Kit.Afflict(p, target, Affliction.Bleed, 3, 4);
			if (hit.Crit && Kit.Ready(p, this, 0, 3f)) Kit.Detonate(p, target, 0.3f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<SurgeonsRazor>().AddIngredient(ItemID.LifeFruit).AddIngredient(ItemID.SoulofFright, 5).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
