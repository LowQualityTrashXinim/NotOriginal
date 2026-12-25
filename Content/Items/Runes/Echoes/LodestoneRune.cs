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
	/// <summary>Lodestone Rune (inspired by the Magnet Sphere): While attacking, fires a crackling orb at your cursor every 2.5s (40% weapon damage).</summary>
	public class LodestoneRune : Rune
	{
		public override int Tier => 4;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 150)) Fire(p, ProjectileID.MagnetSphereBall, p.MountedCenter, Aim(p) * 3f, Pct(HeldDamage(p), 0.4f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.SoulofSight, 2).AddIngredient(ItemID.Wire, 20).AddTile<RuneEtcher>().Register();
		}
	}
}
