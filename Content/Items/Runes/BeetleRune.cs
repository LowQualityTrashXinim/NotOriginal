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
	/// <summary>Getting hit hardens your shell: 15% less damage taken for 3 seconds.</summary>
	public class BeetleRune : Rune
	{
		public override int Tier => 5;

		public override void OnHurt(Player p, Player.HurtInfo info, RuneState st) {
			st.A = 180;
		}

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (st.A > 0) {
				st.A--;
				p.endurance += 0.15f;
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.BeetleHusk, 4).AddTile<RuneEtcher>().Register();
		}
	}
}
