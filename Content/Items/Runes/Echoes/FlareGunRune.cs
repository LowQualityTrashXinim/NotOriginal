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
	/// <summary>Echo of the Flare Gun: Hits have a 20% chance to fire a flare at the enemy (30% damage) and inflict On Fire!.</summary>
	public class FlareGunRune : ItemEchoRune
	{
		protected override int EchoItem => ItemID.FlareGun;

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (!Roll(0.2f)) return;
			for (int i = 0; i < 1; i++) Fire(p, ProjectileID.Flare, p.MountedCenter, (target.Center - p.MountedCenter).SafeNormalize(Vector2.UnitX).RotatedByRandom(0.05f) * 13f, Pct(dmg, 0.3f));
			target.AddBuff(BuffID.OnFire, 120);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.Torch, 30).AddTile<RuneEtcher>().Register();
		}
	}
}
