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
	/// <summary>Once every 20 seconds, the next hit you take is halved.</summary>
	public class WardRune : Rune
	{

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (st.A > 0) st.A--;
		}

		public override void ModifyHurt(Player p, ref Player.HurtModifiers m, RuneState st) {
			if (st.A > 0) return;
			m.FinalDamage *= 0.5f;
			st.A = 1200;
			Dusts(p.Center, DustID.BlueTorch, 16, 4f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.Sapphire, 2).AddIngredient(ItemID.StoneBlock, 10).AddTile<RuneEtcher>().Register();
		}
	}
}
