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
	/// <summary>Your weapon hits have a 40% chance to inflict 3 Bleed.</summary>
	public class ExsanguinatorsGlove : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 4;

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Chance(0.4f)) Kit.Afflict(p, target, Affliction.Bleed, 3, 4);
			if (hit.Crit && Kit.Ready(p, this, 0, 3f)) Kit.Detonate(p, target, 0.4f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.LifeFruit).AddIngredient(ItemID.Ectoplasm, 5).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
