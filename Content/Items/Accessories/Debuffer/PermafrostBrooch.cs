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
	/// <summary>Critical hits inflict 3 Frost (CD: 0.5s).</summary>
	public class PermafrostBrooch : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 3;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Lasting, 0.3f);
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (hit.Crit && Kit.Ready(p, this, 0, 0.5f)) Kit.Afflict(p, target, Affliction.Frost, 3, 3);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.FrostCore).AddIngredient(ItemID.CursedFlame, 10).AddTile(TileID.MythrilAnvil).Register();
			CreateRecipe().AddIngredient(ItemID.FrostCore).AddIngredient(ItemID.Ichor, 10).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
