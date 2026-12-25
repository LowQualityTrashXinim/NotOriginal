using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Tiles;

namespace NotOriginal.Content.Items.Runes.Echoes
{
	/// <summary>Brightsweep Rune (inspired by the Beam Sword): While attacking, fires a sword beam at your cursor every 0.67s (55% weapon damage).</summary>
	public class BrightsweepRune : Rune
	{
		public override int Tier => 3;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 40)) Fire(p, ProjectileID.SwordBeam, p.MountedCenter, Aim(p) * 12f, Pct(HeldDamage(p), 0.55f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.SoulofLight, 4).AddIngredient(ItemID.CrystalShard, 4).AddTile<RuneEtcher>().Register();
		}
	}
}
