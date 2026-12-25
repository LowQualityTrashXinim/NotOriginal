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
	/// <summary>Frostbloom Rune (inspired by the Flower of Frost): While attacking, fires a frostball at your cursor every 0.67s (55% weapon damage).</summary>
	public class FrostbloomRune : Rune
	{
		public override int Tier => 3;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 40)) Fire(p, ProjectileID.BallofFrost, p.MountedCenter, Aim(p) * 9f, Pct(HeldDamage(p), 0.55f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.FrostCore, 1).AddIngredient(ItemID.Shiverthorn, 3).AddTile<RuneEtcher>().Register();
		}
	}
}
