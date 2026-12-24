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
	/// <summary>Kills give you 25% more movement speed for 3 seconds.</summary>
	public class SwiftRune : Rune
	{

		public override void OnKill(Player p, NPC target, Projectile proj, int dmg, RuneState st) {
			st.A = 180;
		}

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (st.A > 0) {
				st.A--;
				p.moveSpeed += 0.25f;
				p.maxRunSpeed += 1.5f;
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.Blinkroot, 2).AddIngredient(ItemID.Feather, 2).AddTile<RuneEtcher>().Register();
		}
	}
}
