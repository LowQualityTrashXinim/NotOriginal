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
	/// <summary>Every 30th hit unleashes an original blast at the enemy (400% damage).</summary>
	public class OriginRune : Rune
	{
		public override int Tier => 5;

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (++st.A % 30 == 0) Burst(p, target.Center, 6f, Pct(dmg, 4f), W5Style.Ink);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ModContent.ItemType<OriginFragment>(), 3).AddTile<RuneEtcher>().Register();
		}
	}
}
