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
	/// <summary>Echo of the Ice Boomerang: Hits have a 15% chance to fire an ice boomerang at the enemy (60% damage) and inflict Frostburn.</summary>
	public class IceBoomerangRune : ItemEchoRune
	{
		protected override int EchoItem => ItemID.IceBoomerang;

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (!Roll(0.15f)) return;
			for (int i = 0; i < 1; i++) Fire(p, ProjectileID.IceBoomerang, p.MountedCenter, (target.Center - p.MountedCenter).SafeNormalize(Vector2.UnitX).RotatedByRandom(0.05f) * 11f, Pct(dmg, 0.6f));
			target.AddBuff(BuffID.Frostburn, 120);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.IceBlock, 25).AddTile<RuneEtcher>().Register();
		}
	}
}
