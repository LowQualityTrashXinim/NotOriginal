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
	/// <summary>Every 3rd weapon hit inflicts 1 Toxin and 1 Bleed.</summary>
	public class TwoHeadedSnakeRing : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 2;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Potency, 0.06f);
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Nth(p, this, 0, 3)) { Kit.Afflict(p, target, Affliction.Toxin, 1, 2); Kit.Afflict(p, target, Affliction.Bleed, 1, 2); }
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Stinger, 8).AddIngredient(ItemID.VilePowder, 15).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.Stinger, 8).AddIngredient(ItemID.ViciousPowder, 15).AddTile(TileID.Anvils).Register();
		}
	}
}
