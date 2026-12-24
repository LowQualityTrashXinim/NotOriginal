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
	/// <summary>Echo of the Thorn Chakram: Hits have a 15% chance to fire a thorn chakram at the enemy (60% damage) and inflict poison.</summary>
	public class ThornChakramRune : ItemEchoRune
	{
		public override int Tier => 2;
		protected override int EchoItem => ItemID.ThornChakram;

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (!Roll(0.15f)) return;
			for (int i = 0; i < 1; i++) Fire(p, ProjectileID.ThornChakram, p.MountedCenter, (target.Center - p.MountedCenter).SafeNormalize(Vector2.UnitX).RotatedByRandom(0.05f) * 12f, Pct(dmg, 0.6f));
			target.AddBuff(BuffID.Poisoned, 180);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.Stinger, 4).AddIngredient(ItemID.Vine, 2).AddTile<RuneEtcher>().Register();
		}
	}
}
