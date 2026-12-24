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
	/// <summary>Echo of the Phantasm: Hits have a 30% chance to fire a phantasm arrow at the enemy (50% damage).</summary>
	public class PhantasmRune : ItemEchoRune
	{
		public override int Tier => 5;
		protected override int EchoItem => ItemID.Phantasm;

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (!Roll(0.3f)) return;
			for (int i = 0; i < 1; i++) Fire(p, ProjectileID.PhantasmArrow, p.MountedCenter, (target.Center - p.MountedCenter).SafeNormalize(Vector2.UnitX).RotatedByRandom(0.05f) * 15f, Pct(dmg, 0.5f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.FragmentVortex, 5).AddTile<RuneEtcher>().Register();
		}
	}
}
