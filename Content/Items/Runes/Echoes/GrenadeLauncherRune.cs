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
	/// <summary>Echo of the Grenade Launcher: While attacking, fires a grenade at your cursor every 1.16667s (90% weapon damage).</summary>
	public class GrenadeLauncherRune : ItemEchoRune
	{
		public override int Tier => 4;
		protected override int EchoItem => ItemID.GrenadeLauncher;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 70)) Fire(p, ProjectileID.GrenadeI, p.MountedCenter, Aim(p) * 10f, Pct(HeldDamage(p), 0.9f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.Grenade, 20).AddTile<RuneEtcher>().Register();
		}
	}
}
