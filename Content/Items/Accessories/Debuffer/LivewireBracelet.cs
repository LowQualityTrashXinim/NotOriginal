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
	/// <summary>Critical hits inflict 3 Shock (CD: 0.5s).</summary>
	public class LivewireBracelet : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 2;

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (hit.Crit && Kit.Ready(p, this, 0, 0.5f)) Kit.Afflict(p, target, Affliction.Shock, 3, 2);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Wire, 30).AddIngredient(ItemID.Obsidian, 10).AddTile(TileID.Anvils).Register();
		}
	}
}
