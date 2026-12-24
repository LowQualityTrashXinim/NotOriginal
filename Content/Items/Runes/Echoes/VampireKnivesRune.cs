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
	/// <summary>Echo of the Vampire Knives: Hits have a 20% chance to fire a vampire knife at the enemy (40% damage).</summary>
	public class VampireKnivesRune : ItemEchoRune
	{
		public override int Tier => 4;
		protected override int EchoItem => ItemID.VampireKnives;

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (!Roll(0.2f)) return;
			for (int i = 0; i < 1; i++) Fire(p, ProjectileID.VampireKnife, p.MountedCenter, (target.Center - p.MountedCenter).SafeNormalize(Vector2.UnitX).RotatedByRandom(0.05f) * 14f, Pct(dmg, 0.4f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.SoulofNight, 3).AddRecipeGroup("NotOriginal:EvilChunk", 3).AddTile<RuneEtcher>().Register();
		}
	}
}
