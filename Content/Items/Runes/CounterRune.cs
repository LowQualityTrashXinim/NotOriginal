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
	/// <summary>Getting hit releases a blast around you (150% weapon damage), every 3 seconds at most.</summary>
	public class CounterRune : Rune
	{
		public override int Tier => 4;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (st.A > 0) st.A--;
		}

		public override void OnHurt(Player p, Player.HurtInfo info, RuneState st) {
			if (st.A > 0) return;
			st.A = 180;
			Burst(p, p.Center, 4f, Pct(HeldDamage(p), 1.5f), W5Style.Light);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.SoulofMight, 3).AddIngredient(ItemID.HallowedBar, 2).AddTile<RuneEtcher>().Register();
		}
	}
}
