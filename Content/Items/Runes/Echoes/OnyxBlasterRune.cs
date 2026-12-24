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
	/// <summary>Echo of the Onyx Blaster: Hits have a 20% chance to fire an onyx bolt at the enemy (60% damage).</summary>
	public class OnyxBlasterRune : ItemEchoRune
	{
		public override int Tier => 3;
		protected override int EchoItem => ItemID.OnyxBlaster;

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (!Roll(0.2f)) return;
			for (int i = 0; i < 1; i++) Fire(p, ProjectileID.BlackBolt, p.MountedCenter, (target.Center - p.MountedCenter).SafeNormalize(Vector2.UnitX).RotatedByRandom(0.05f) * 10f, Pct(dmg, 0.6f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.SoulofNight, 3).AddIngredient(ItemID.Obsidian, 10).AddTile<RuneEtcher>().Register();
		}
	}
}
