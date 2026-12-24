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
	/// <summary>Every 4 seconds, fires a homing star at the farthest enemy in range (120% weapon damage).</summary>
	public class CompassRune : Rune
	{
		public override int Tier => 5;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (++st.A < 240) return;
			NPC far = null;
			foreach (NPC n in Near(p.Center, 40f)) if (n.CanBeChasedBy() && (far == null || n.Distance(p.Center) > far.Distance(p.Center))) far = n;
			if (far == null) return;
			st.A = 0;
			Bolt(p, p.Center, far.Center, Pct(HeldDamage(p), 1.2f), W5Style.Star, 1, 14f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ModContent.ItemType<StarchartVellum>(), 4).AddTile<RuneEtcher>().Register();
		}
	}
}
