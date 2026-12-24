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
	/// <summary>Echo of the Blizzard Staff: Hits have a 30% chance to call icicles down from the sky onto the enemy (30% damage).</summary>
	public class BlizzardStaffRune : ItemEchoRune
	{
		public override int Tier => 4;
		protected override int EchoItem => ItemID.BlizzardStaff;

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (!Roll(0.3f) || !Cool(st, 12)) return;
			for (int i = 0; i < 3; i++) FromSky(p, ProjectileID.Blizzard, target.Center, 16f, Pct(dmg, 0.3f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.FrostCore, 2).AddIngredient(ItemID.Ectoplasm, 1).AddTile<RuneEtcher>().Register();
		}
	}
}
