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
	/// <summary>+8 defense; once a second, scorches enemies within 8 tiles (30% weapon damage).</summary>
	public class SovereignRune : Rune
	{
		public override int Tier => 5;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			p.statDefense += 8;
			if (++st.A < 60) return;
			st.A = 0;
			if (Near(p.Center, 8f).Exists(n => n.CanBeChasedBy())) Burst(p, p.Center, 8f, Pct(HeldDamage(p), 0.3f), W5Style.Sand);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ModContent.ItemType<PharaohsGilt>(), 3).AddIngredient(ItemID.BeetleHusk, 2).AddTile<RuneEtcher>().Register();
		}
	}
}
