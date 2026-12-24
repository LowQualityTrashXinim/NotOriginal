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
	/// <summary>Echo of the Blowpipe: While attacking, fires a seed at your cursor every 0.333333s (20% weapon damage).</summary>
	public class BlowpipeRune : ItemEchoRune
	{
		protected override int EchoItem => ItemID.Blowpipe;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 20)) Fire(p, ProjectileID.Seed, p.MountedCenter, Aim(p) * 12f, Pct(HeldDamage(p), 0.2f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.Seed, 20).AddTile<RuneEtcher>().Register();
		}
	}
}
