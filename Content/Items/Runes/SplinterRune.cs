using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Common.Utils;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Tiles;

namespace NotOriginal.Content.Items.Runes
{
	/// <summary>Projectile hits split into 2 small bolts (30% damage).</summary>
	public class SplinterRune : Rune
	{
		public override int Tier => 3;

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (proj == null) return;
			for (int k = -1; k <= 1; k += 2) Bolt(p, target.Center, target.Center + proj.velocity.RotatedBy(0.6f * k), Pct(dmg, 0.3f), W5Style.Star, 0, 10f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.SoulofLight, 2).AddIngredient(ItemID.CrystalShard, 5).AddTile<RuneEtcher>().Register();
		}
	}
}
