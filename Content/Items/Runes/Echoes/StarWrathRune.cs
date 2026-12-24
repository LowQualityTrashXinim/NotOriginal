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
	/// <summary>Echo of the Star Wrath: Hits have a 40% chance to call a wrathful star down from the sky onto the enemy (60% damage).</summary>
	public class StarWrathRune : ItemEchoRune
	{
		public override int Tier => 5;
		protected override int EchoItem => ItemID.StarWrath;

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (!Roll(0.4f) || !Cool(st, 15)) return;
			for (int i = 0; i < 1; i++) FromSky(p, ProjectileID.StarWrath, target.Center, 18f, Pct(dmg, 0.6f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.FragmentSolar, 4).AddIngredient(ItemID.FallenStar, 5).AddTile<RuneEtcher>().Register();
		}
	}
}
