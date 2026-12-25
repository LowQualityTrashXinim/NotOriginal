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
	/// <summary>Breachspray Rune (inspired by the Tactical Shotgun): While attacking, fires a burst of buckshot every 1.33s (25% weapon damage each).</summary>
	public class BreachsprayRune : Rune
	{
		public override int Tier => 4;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 80)) Fan(p, ProjectileID.Bullet, p.MountedCenter, Aim(p), 6, 0.3f, 12f, Pct(HeldDamage(p), 0.25f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.IllegalGunParts, 1).AddIngredient(ItemID.SoulofMight, 3).AddTile<RuneEtcher>().Register();
		}
	}
}
