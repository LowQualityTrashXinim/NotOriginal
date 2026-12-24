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
	/// <summary>Every 7th hit carves a beam through the enemy (120% damage).</summary>
	public class TerraRune : Rune
	{
		public override int Tier => 4;

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (++st.A % 7 != 0) return;
			Vector2 d = (target.Center - p.Center).SafeNormalize(Vector2.UnitX) * 140f;
			Beam(p, target.Center - d, target.Center + d, Pct(dmg, 1.2f), W5Style.Leaf);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.ChlorophyteBar, 3).AddIngredient(ItemID.HallowedBar, 3).AddTile<RuneEtcher>().Register();
		}
	}
}
