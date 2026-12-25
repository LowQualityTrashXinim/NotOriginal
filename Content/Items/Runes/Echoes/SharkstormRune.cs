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
	/// <summary>Sharkstorm Rune (inspired by the Tempest Staff): Hits have a 20% chance to fire a sharknado shark at the enemy (50% damage).</summary>
	public class SharkstormRune : Rune
	{
		public override int Tier => 5;

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (!Roll(0.2f)) return;
			for (int i = 0; i < 1; i++) Fire(p, ProjectileID.MiniSharkron, p.MountedCenter, (target.Center - p.MountedCenter).SafeNormalize(Vector2.UnitX).RotatedByRandom(0.05f) * 12f, Pct(dmg, 0.5f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.FishronWings, 1).AddIngredient(ItemID.SharkFin, 2).AddTile<RuneEtcher>().Register();
		}
	}
}
