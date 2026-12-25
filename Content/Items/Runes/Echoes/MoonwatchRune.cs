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
	/// <summary>Moonwatch Rune (inspired by the Lunar Portal Staff): Critical hits fire a lunar laser at the enemy (100% damage), every 0.67s at most.</summary>
	public class MoonwatchRune : Rune
	{
		public override int Tier => 5;

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (hit.Crit && Cool(st, 40)) Fire(p, ProjectileID.MoonlordTurretLaser, p.MountedCenter, (target.Center - p.MountedCenter).SafeNormalize(Vector2.UnitX) * 14f, Pct(dmg, 1.0f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.LunarBar, 3).AddIngredient(ItemID.FragmentStardust, 2).AddTile<RuneEtcher>().Register();
		}
	}
}
