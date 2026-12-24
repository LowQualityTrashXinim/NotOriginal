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
	/// <summary>Echo of the Rocket Launcher: While attacking, fires a rocket at your cursor every 1.5s (100% weapon damage).</summary>
	public class RocketLauncherRune : ItemEchoRune
	{
		public override int Tier => 4;
		protected override int EchoItem => ItemID.RocketLauncher;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 90)) Fire(p, ProjectileID.RocketI, p.MountedCenter, Aim(p) * 10f, Pct(HeldDamage(p), 1.0f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.SoulofMight, 3).AddIngredient(ItemID.ExplosivePowder, 5).AddTile<RuneEtcher>().Register();
		}
	}
}
