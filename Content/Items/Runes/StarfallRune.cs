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
	/// <summary>Critical hits call down a falling star (80% damage).</summary>
	public class StarfallRune : Rune
	{

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (hit.Crit) Bolt(p, target.Center - new Vector2(Main.rand.NextFloat(-80f, 80f), 560f), target.Center, Pct(dmg, 0.8f), W5Style.Star, 3, 12f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.FallenStar, 3).AddTile<RuneEtcher>().Register();
		}
	}
}
