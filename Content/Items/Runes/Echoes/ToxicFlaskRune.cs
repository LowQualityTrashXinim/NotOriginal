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
	/// <summary>Echo of the Toxic Flask: Hits have a 20% chance to fire a toxic flask at the enemy (60% damage).</summary>
	public class ToxicFlaskRune : ItemEchoRune
	{
		public override int Tier => 5;
		protected override int EchoItem => ItemID.ToxicFlask;

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (!Roll(0.2f)) return;
			for (int i = 0; i < 1; i++) Fire(p, ProjectileID.ToxicFlask, p.MountedCenter, (target.Center - p.MountedCenter).SafeNormalize(Vector2.UnitX).RotatedByRandom(0.05f) * 9f, Pct(dmg, 0.6f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.VialofVenom, 3).AddIngredient(ItemID.Bottle, 3).AddTile<RuneEtcher>().Register();
		}
	}
}
