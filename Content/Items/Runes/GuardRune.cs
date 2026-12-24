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
	/// <summary>+3 defense; getting hit gives +10 defense for 2 seconds.</summary>
	public class GuardRune : Rune
	{

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			p.statDefense += 3;
			if (st.A > 0) {
				st.A--;
				p.statDefense += 10;
			}
		}

		public override void OnHurt(Player p, Player.HurtInfo info, RuneState st) {
			st.A = 120;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddRecipeGroup(RecipeGroupID.IronBar, 3).AddIngredient(ItemID.StoneBlock, 20).AddTile<RuneEtcher>().Register();
		}
	}
}
