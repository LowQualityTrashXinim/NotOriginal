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
	/// <summary>Blazebloom Rune (inspired by the Flower of Fire): While attacking, fires a fireball at your cursor every 0.67s (50% weapon damage).</summary>
	public class BlazebloomRune : Rune
	{
		public override int Tier => 2;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 40)) Fire(p, ProjectileID.BallofFire, p.MountedCenter, Aim(p) * 9f, Pct(HeldDamage(p), 0.5f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.Fireblossom, 3).AddIngredient(ItemID.HellstoneBar, 2).AddTile<RuneEtcher>().Register();
		}
	}
}
