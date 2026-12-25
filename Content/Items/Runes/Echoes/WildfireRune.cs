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
	/// <summary>Wildfire Rune (inspired by the Flamethrower): While attacking, fires flames at your cursor every 0.1s (12% weapon damage).</summary>
	public class WildfireRune : Rune
	{
		public override int Tier => 4;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 6)) Fire(p, ProjectileID.Flames, p.MountedCenter, Aim(p) * 8f, Pct(HeldDamage(p), 0.12f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.Gel, 30).AddIngredient(ItemID.SoulofFright, 2).AddTile<RuneEtcher>().Register();
		}
	}
}
