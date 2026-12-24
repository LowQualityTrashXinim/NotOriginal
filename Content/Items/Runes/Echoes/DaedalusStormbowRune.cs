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
	/// <summary>Echo of the Daedalus Stormbow: Hits have a 30% chance to call holy arrows down from the sky onto the enemy (40% damage).</summary>
	public class DaedalusStormbowRune : ItemEchoRune
	{
		public override int Tier => 3;
		protected override int EchoItem => ItemID.DaedalusStormbow;

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (!Roll(0.3f) || !Cool(st, 20)) return;
			for (int i = 0; i < 3; i++) FromSky(p, ProjectileID.HolyArrow, target.Center, 18f, Pct(dmg, 0.4f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.HallowedBar, 4).AddTile<RuneEtcher>().Register();
		}
	}
}
