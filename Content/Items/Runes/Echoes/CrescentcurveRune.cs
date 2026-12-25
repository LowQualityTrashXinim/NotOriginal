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
	/// <summary>Crescentcurve Rune (inspired by the Bananarang): While attacking, fires a banana boomerang at your cursor every 1s (60% weapon damage).</summary>
	public class CrescentcurveRune : Rune
	{
		public override int Tier => 3;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 60)) Fire(p, ProjectileID.Bananarang, p.MountedCenter, Aim(p) * 12f, Pct(HeldDamage(p), 0.6f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.Banana, 1).AddIngredient(ItemID.SoulofLight, 2).AddTile<RuneEtcher>().Register();
		}
	}
}
