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
	/// <summary>Batcall Rune (inspired by the Hellwing Bow): While attacking, fires a fire bat at your cursor every 0.67s (45% weapon damage).</summary>
	public class BatcallRune : Rune
	{
		public override int Tier => 2;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 40)) Fire(p, ProjectileID.Hellwing, p.MountedCenter, Aim(p) * 10f, Pct(HeldDamage(p), 0.45f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.HellstoneBar, 4).AddIngredient(ItemID.Obsidian, 10).AddTile<RuneEtcher>().Register();
		}
	}
}
