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
	/// <summary>Every 10th hit rains 5 stars around the enemy (60% damage).</summary>
	public class CelestialRune : Rune
	{
		public override int Tier => 5;

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (++st.A % 10 != 0) return;
			for (int i = 0; i < 5; i++) Bolt(p, target.Center + new Vector2(Main.rand.NextFloat(-160f, 160f), -560f), target.Center + new Vector2(Main.rand.NextFloat(-60f, 60f), 0f), Pct(dmg, 0.6f), W5Style.Star, 3, 13f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.LunarBar, 3).AddIngredient(ItemID.FallenStar, 5).AddTile<RuneEtcher>().Register();
		}
	}
}
