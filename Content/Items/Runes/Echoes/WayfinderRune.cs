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
	/// <summary>Wayfinder Rune (inspired by the Magic Missile): While attacking, fires a guided missile at your cursor every 1s (60% weapon damage).</summary>
	public class WayfinderRune : Rune
	{
		public override int Tier => 2;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 60)) Fire(p, ProjectileID.MagicMissile, p.MountedCenter, Aim(p) * 8f, Pct(HeldDamage(p), 0.6f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.FallenStar, 3).AddIngredient(ItemID.Glass, 10).AddTile<RuneEtcher>().Register();
		}
	}
}
