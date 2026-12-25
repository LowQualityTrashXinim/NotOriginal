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
	/// <summary>Haunthew Rune (inspired by the Possessed Hatchet): While attacking, fires a haunted axe at your cursor every 1s (80% weapon damage).</summary>
	public class HaunthewRune : Rune
	{
		public override int Tier => 4;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 60)) Fire(p, ProjectileID.PossessedHatchet, p.MountedCenter, Aim(p) * 13f, Pct(HeldDamage(p), 0.8f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.LihzahrdBrick, 10).AddIngredient(ItemID.SoulofMight, 3).AddTile<RuneEtcher>().Register();
		}
	}
}
