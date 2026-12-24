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
	/// <summary>Echo of the Swordfish: Hits have a 25% chance to fire a water jet at the enemy (30% damage).</summary>
	public class SwordfishRune : ItemEchoRune
	{
		public override int Tier => 2;
		protected override int EchoItem => ItemID.Swordfish;

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (!Roll(0.25f)) return;
			for (int i = 0; i < 1; i++) Fire(p, ProjectileID.WaterStream, p.MountedCenter, (target.Center - p.MountedCenter).SafeNormalize(Vector2.UnitX).RotatedByRandom(0.05f) * 10f, Pct(dmg, 0.3f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.Coral, 3).AddIngredient(ItemID.SharkFin, 1).AddTile<RuneEtcher>().Register();
		}
	}
}
