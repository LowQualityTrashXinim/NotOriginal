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
	/// <summary>Halodisc Rune (inspired by the Light Disc): While attacking, fires a spinning disc at your cursor every 0.92s (65% weapon damage).</summary>
	public class HalodiscRune : Rune
	{
		public override int Tier => 3;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 55)) Fire(p, ProjectileID.LightDisc, p.MountedCenter, Aim(p) * 13f, Pct(HeldDamage(p), 0.65f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.HallowedBar, 3).AddIngredient(ItemID.SoulofLight, 3).AddTile<RuneEtcher>().Register();
		}
	}
}
