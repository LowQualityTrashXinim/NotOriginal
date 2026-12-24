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
	/// <summary>Echo of the Frostbrand: While attacking, fires a frost bolt at your cursor every 0.583333s (45% weapon damage).</summary>
	public class FrostbrandRune : ItemEchoRune
	{
		public override int Tier => 3;
		protected override int EchoItem => ItemID.Frostbrand;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 35)) Fire(p, ProjectileID.FrostBoltSword, p.MountedCenter, Aim(p) * 11f, Pct(HeldDamage(p), 0.45f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.FrostCore, 1).AddIngredient(ItemID.IceBlock, 30).AddTile<RuneEtcher>().Register();
		}
	}
}
