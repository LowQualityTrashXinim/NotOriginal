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
	/// <summary>Echo of the The Horseman's Blade: Hits have a 25% chance to fire a flaming pumpkin at the enemy (60% damage).</summary>
	public class TheHorsemansBladeRune : ItemEchoRune
	{
		public override int Tier => 5;
		protected override int EchoItem => ItemID.TheHorsemansBlade;

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (!Roll(0.25f)) return;
			for (int i = 0; i < 1; i++) Fire(p, ProjectileID.FlamingJack, p.MountedCenter, (target.Center - p.MountedCenter).SafeNormalize(Vector2.UnitX).RotatedByRandom(0.05f) * 8f, Pct(dmg, 0.6f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.SpookyWood, 20).AddIngredient(ItemID.Pumpkin, 10).AddTile<RuneEtcher>().Register();
		}
	}
}
