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
	/// <summary>Echo of the Starfury: Hits have a 30% chance to call a star down from the sky onto the enemy (70% damage).</summary>
	public class StarfuryRune : ItemEchoRune
	{
		protected override int EchoItem => ItemID.Starfury;

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (!Roll(0.3f) || !Cool(st, 20)) return;
			for (int i = 0; i < 1; i++) FromSky(p, ProjectileID.Starfury, target.Center, 16f, Pct(dmg, 0.7f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.FallenStar, 4).AddIngredient(ItemID.Feather, 2).AddTile<RuneEtcher>().Register();
		}
	}
}
