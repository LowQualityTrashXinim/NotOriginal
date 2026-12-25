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
	/// <summary>Gloomstring Rune (inspired by the Shadowflame Bow): Hits have a 25% chance to fire a shadowflame arrow at the enemy (45% damage).</summary>
	public class GloomstringRune : Rune
	{
		public override int Tier => 3;

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (!Roll(0.25f)) return;
			for (int i = 0; i < 1; i++) Fire(p, ProjectileID.ShadowFlameArrow, p.MountedCenter, (target.Center - p.MountedCenter).SafeNormalize(Vector2.UnitX).RotatedByRandom(0.05f) * 13f, Pct(dmg, 0.45f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.SoulofNight, 4).AddTile<RuneEtcher>().Register();
		}
	}
}
