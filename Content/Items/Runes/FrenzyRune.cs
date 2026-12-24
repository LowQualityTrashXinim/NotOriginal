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
	/// <summary>Kills give 20% more attack speed for 3 seconds.</summary>
	public class FrenzyRune : Rune
	{
		public override int Tier => 4;

		public override void OnKill(Player p, NPC target, Projectile proj, int dmg, RuneState st) {
			st.A = 180;
		}

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (st.A > 0) st.A--;
		}

		public override void UseSpeed(Player p, Item weapon, ref float mult, RuneState st) {
			if (st.A > 0) mult *= 1.2f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.SoulofFright, 3).AddIngredient(ItemID.Feather, 5).AddTile<RuneEtcher>().Register();
		}
	}
}
