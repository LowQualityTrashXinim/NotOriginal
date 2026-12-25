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
	/// <summary>Gilding Rune (inspired by the Golden Shower): While attacking, fires a stream of ichor at your cursor every 0.2s (20% weapon damage).</summary>
	public class GildingRune : Rune
	{
		public override int Tier => 3;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 12)) Fire(p, ProjectileID.GoldenShowerFriendly, p.MountedCenter, Aim(p) * 10f, Pct(HeldDamage(p), 0.2f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.Ichor, 8).AddTile<RuneEtcher>().Register();
		}
	}
}
