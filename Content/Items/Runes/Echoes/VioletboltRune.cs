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
	/// <summary>Violetbolt Rune (inspired by the Amethyst Staff): While attacking, fires an amethyst bolt at your cursor every 0.58s (40% weapon damage).</summary>
	public class VioletboltRune : Rune
	{

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 35)) Fire(p, ProjectileID.AmethystBolt, p.MountedCenter, Aim(p) * 10f, Pct(HeldDamage(p), 0.4f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.Amethyst, 6).AddTile<RuneEtcher>().Register();
		}
	}
}
