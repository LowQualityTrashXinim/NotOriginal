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
	/// <summary>Every 6th weapon hit inflicts 3 Bleed and heals 2 life.</summary>
	public class LeechJar : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 1;

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Nth(p, this, 0, 6)) { Kit.Afflict(p, target, Affliction.Bleed, 3, 1); Kit.Heal(p, 2); }
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Lens, 3).AddIngredient(ItemID.Deathweed, 2).AddTile(TileID.Anvils).Register();
		}
	}
}
