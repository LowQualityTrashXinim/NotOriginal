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
	/// <summary>Echo of the Crimson Rod: Hits have a 30% chance to call blood rain down from the sky onto the enemy (25% damage).</summary>
	public class CrimsonRodRune : ItemEchoRune
	{
		public override int Tier => 2;
		protected override int EchoItem => ItemID.CrimsonRod;

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (!Roll(0.3f) || !Cool(st, 10)) return;
			for (int i = 0; i < 3; i++) FromSky(p, ProjectileID.BloodRain, target.Center, 12f, Pct(dmg, 0.25f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddRecipeGroup("NotOriginal:EvilBar", 4).AddTile<RuneEtcher>().Register();
		}
	}
}
