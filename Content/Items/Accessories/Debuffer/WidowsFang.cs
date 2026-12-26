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
	/// <summary>Your weapon hits have a 35% chance to inflict 3 Toxin.</summary>
	public class WidowsFang : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 2;

		protected override void Update(Player p) {
			if (Kit.Hurt(p)) Kit.Give(p, Stat.Potency, 0.2f);
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Chance(0.35f)) Kit.Afflict(p, target, Affliction.Toxin, 3, 2);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Stinger, 8).AddIngredient(ItemID.JungleSpores, 5).AddTile(TileID.Anvils).Register();
		}
	}
}
