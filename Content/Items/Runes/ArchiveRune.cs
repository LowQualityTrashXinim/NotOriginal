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
	/// <summary>Every 5th hit on the same enemy writes it a page: an ink blast for 150% damage.</summary>
	public class ArchiveRune : Rune
	{
		public override int Tier => 3;

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			st.Marks.TryGetValue(target.whoAmI, out int c);
			c++;
			if (c >= 5) {
				c = 0;
				Burst(p, target.Center, 3f, Pct(dmg, 1.5f), W5Style.Ink);
			}
			st.Marks[target.whoAmI] = c;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ModContent.ItemType<ArchiveFragment>(), 3).AddTile<RuneEtcher>().Register();
		}
	}
}
