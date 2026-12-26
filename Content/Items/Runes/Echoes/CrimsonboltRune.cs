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
	/// <summary>Crimsonbolt Rune (inspired by the Ruby Staff): While attacking, fires a ruby bolt at your cursor every 0.45s (39% weapon damage).</summary>
	public class CrimsonboltRune : Rune
	{

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 27)) Fire(p, ProjectileID.RubyBolt, p.MountedCenter, Aim(p) * 12f, Pct(HeldDamage(p), 0.39f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.Ruby, 6).AddTile<RuneEtcher>().Register();
		}
	}
}
