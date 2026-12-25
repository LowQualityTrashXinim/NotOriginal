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
	/// <summary>Thicketvolley Rune (inspired by the Chlorophyte Shotbow): While attacking, fires chlorophyte arrows every 1s (35% weapon damage each).</summary>
	public class ThicketvolleyRune : Rune
	{
		public override int Tier => 4;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 60)) Fan(p, ProjectileID.ChlorophyteArrow, p.MountedCenter, Aim(p), 3, 0.12f, 13f, Pct(HeldDamage(p), 0.35f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.ChlorophyteBar, 4).AddTile<RuneEtcher>().Register();
		}
	}
}
