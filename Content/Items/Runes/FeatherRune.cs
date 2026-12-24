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
	/// <summary>You fall slowly while holding the weapon and can jump a little higher.</summary>
	public class FeatherRune : Rune
	{

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			p.slowFall = !p.controlDown;
			p.jumpSpeedBoost += 1f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.Feather, 5).AddTile<RuneEtcher>().Register();
		}
	}
}
