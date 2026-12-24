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
	/// <summary>Echo of the Terra Blade: While attacking, fires a terra beam at your cursor every 0.666667s (70% weapon damage).</summary>
	public class TerraBladeRune : ItemEchoRune
	{
		public override int Tier => 4;
		protected override int EchoItem => ItemID.TerraBlade;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 40)) Fire(p, ProjectileID.TerraBeam, p.MountedCenter, Aim(p) * 13f, Pct(HeldDamage(p), 0.7f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.ChlorophyteBar, 3).AddIngredient(ItemID.BrokenHeroSword, 1).AddTile<RuneEtcher>().Register();
		}
	}
}
