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
	/// <summary>Echo of the Leaf Blower: While attacking, fires a razor leaf at your cursor every 0.166667s (20% weapon damage).</summary>
	public class LeafBlowerRune : ItemEchoRune
	{
		public override int Tier => 4;
		protected override int EchoItem => ItemID.LeafBlower;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 10)) Fire(p, ProjectileID.Leaf, p.MountedCenter, Aim(p) * 12f, Pct(HeldDamage(p), 0.2f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.ChlorophyteBar, 2).AddIngredient(ItemID.Vine, 3).AddTile<RuneEtcher>().Register();
		}
	}
}
