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
	/// <summary>Echo of the Flamarang: While attacking, fires a flamarang at your cursor every 1.25s (70% weapon damage).</summary>
	public class FlamarangRune : ItemEchoRune
	{
		public override int Tier => 2;
		protected override int EchoItem => ItemID.Flamarang;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 75)) Fire(p, ProjectileID.Flamarang, p.MountedCenter, Aim(p) * 12f, Pct(HeldDamage(p), 0.7f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.HellstoneBar, 4).AddTile<RuneEtcher>().Register();
		}
	}
}
