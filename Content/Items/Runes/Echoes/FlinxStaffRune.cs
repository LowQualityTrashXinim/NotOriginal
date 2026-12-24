using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Tiles;

namespace NotOriginal.Content.Items.Runes.Echoes
{
	/// <summary>Echo of the Flinx Staff: Getting hit gives +8 defense for 2 seconds.</summary>
	public class FlinxStaffRune : ItemEchoRune
	{
		protected override int EchoItem => ItemID.FlinxStaff;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (st.A > 0) {
				st.A--;
				p.statDefense += 8;
			}
		}

		public override void OnHurt(Player p, Player.HurtInfo info, RuneState st) {
			st.A = 120;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.FlinxFur, 3).AddTile<RuneEtcher>().Register();
		}
	}
}
