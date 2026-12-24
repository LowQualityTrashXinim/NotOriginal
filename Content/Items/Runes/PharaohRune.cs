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
	/// <summary>Critical hits raise a sandstorm (60% damage), every 2 seconds at most.</summary>
	public class PharaohRune : Rune
	{
		public override int Tier => 5;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (st.A > 0) st.A--;
		}

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (!hit.Crit || st.A > 0) return;
			st.A = 120;
			Tornado(p, target.Center, (target.Center - p.Center).SafeNormalize(Vector2.UnitX) * 2f, Pct(dmg, 0.6f), W5Style.Sand);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ModContent.ItemType<PharaohsGilt>(), 4).AddTile<RuneEtcher>().Register();
		}
	}
}
