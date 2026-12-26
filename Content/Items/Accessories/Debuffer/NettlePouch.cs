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
	/// <summary>Your weapon hits have a 25% chance to inflict 2 Toxin.</summary>
	public class NettlePouch : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 1;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Potency, 0.08f);
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Chance(0.25f)) Kit.Afflict(p, target, Affliction.Toxin, 2, 1);
		}

		public override void OnHurt(Player p, Player.HurtInfo info) {
			if (Kit.Ready(p, this, 0, 3f)) Kit.Miasma(p, 6f, Affliction.Toxin, 2, 1);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Acorn, 10).AddIngredient(ItemID.Deathweed, 2).AddTile(TileID.Anvils).Register();
		}
	}
}
