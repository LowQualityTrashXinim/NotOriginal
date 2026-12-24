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
	/// <summary>Every 3 seconds, fires a homing wisp at the nearest enemy (50% weapon damage).</summary>
	public class WispRune : Rune
	{
		public override int Tier => 2;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (++st.A < 180) return;
			NPC t = Near(p.Center, 35f).Find(n => n.CanBeChasedBy());
			if (t == null) return;
			st.A = 0;
			Bolt(p, p.Center, t.Center, Pct(HeldDamage(p), 0.5f), W5Style.Light, 1, 9f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ModContent.ItemType<WispCinder>(), 3).AddTile<RuneEtcher>().Register();
		}
	}
}
