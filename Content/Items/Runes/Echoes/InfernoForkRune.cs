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
	/// <summary>Echo of the Inferno Fork: Hits have a 20% chance to fire an inferno bolt at the enemy (70% damage).</summary>
	public class InfernoForkRune : ItemEchoRune
	{
		public override int Tier => 4;
		protected override int EchoItem => ItemID.InfernoFork;

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (!Roll(0.2f)) return;
			for (int i = 0; i < 1; i++) Fire(p, ProjectileID.InfernoFriendlyBolt, p.MountedCenter, (target.Center - p.MountedCenter).SafeNormalize(Vector2.UnitX).RotatedByRandom(0.05f) * 10f, Pct(dmg, 0.7f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.Ectoplasm, 2).AddIngredient(ItemID.HellstoneBar, 4).AddTile<RuneEtcher>().Register();
		}
	}
}
