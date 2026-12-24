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
	/// <summary>Echo of the True Excalibur: While attacking, fires a light beam at your cursor every 0.833333s (70% weapon damage).</summary>
	public class TrueExcaliburRune : ItemEchoRune
	{
		public override int Tier => 4;
		protected override int EchoItem => ItemID.TrueExcalibur;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 50)) Fire(p, ProjectileID.LightBeam, p.MountedCenter, Aim(p) * 12f, Pct(HeldDamage(p), 0.7f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.HallowedBar, 5).AddIngredient(ItemID.SoulofSight, 2).AddTile<RuneEtcher>().Register();
		}
	}
}
