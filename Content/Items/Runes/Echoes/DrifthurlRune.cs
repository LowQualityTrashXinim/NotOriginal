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
	/// <summary>Drifthurl Rune (inspired by the Snowball Cannon): While attacking, fires a snowball at your cursor every 0.33s (25% weapon damage).</summary>
	public class DrifthurlRune : Rune
	{

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 20)) Fire(p, ProjectileID.SnowBallFriendly, p.MountedCenter, Aim(p) * 10f, Pct(HeldDamage(p), 0.25f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.SnowBlock, 30).AddTile<RuneEtcher>().Register();
		}
	}
}
