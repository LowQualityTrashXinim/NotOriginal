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
	/// <summary>Bloomshot Rune (inspired by the Venus Magnum): While attacking, fires a homing bullet at your cursor every 0.33s (30% weapon damage).</summary>
	public class BloomshotRune : Rune
	{
		public override int Tier => 4;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 20)) Fire(p, ProjectileID.ChlorophyteBullet, p.MountedCenter, Aim(p) * 13f, Pct(HeldDamage(p), 0.3f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.ChlorophyteBar, 3).AddTile<RuneEtcher>().Register();
		}
	}
}
