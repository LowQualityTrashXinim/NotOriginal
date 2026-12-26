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
	/// <summary>Every 3rd weapon hit inflicts 1 Bleed, 1 Burn, 1 Frost and 1 Shock.</summary>
	public class PrismOfMaladies : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 4;

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Nth(p, this, 0, 3)) { Kit.Afflict(p, target, Affliction.Bleed, 1, 4); Kit.Afflict(p, target, Affliction.Burn, 1, 4); Kit.Afflict(p, target, Affliction.Frost, 1, 4); Kit.Afflict(p, target, Affliction.Shock, 1, 4); }
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.LifeFruit).AddIngredient(ItemID.VialofVenom, 10).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
