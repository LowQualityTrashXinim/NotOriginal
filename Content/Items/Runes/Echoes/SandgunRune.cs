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
	/// <summary>Echo of the Sandgun: While attacking, fires a ball of sand at your cursor every 0.666667s (40% weapon damage).</summary>
	public class SandgunRune : ItemEchoRune
	{
		protected override int EchoItem => ItemID.Sandgun;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 40)) Fire(p, ProjectileID.SandBallGun, p.MountedCenter, Aim(p) * 10f, Pct(HeldDamage(p), 0.4f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.SandBlock, 40).AddTile<RuneEtcher>().Register();
		}
	}
}
