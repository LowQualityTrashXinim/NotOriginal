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
	/// <summary>Two stars circle you and strike enemies (40% weapon damage).</summary>
	public class StardustRune : Rune
	{
		public override int Tier => 5;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			Orbit(p, st, false, W5Style.Star, Pct(HeldDamage(p), 0.4f), 72f, 0f);
			Orbit(p, st, true, W5Style.Star, Pct(HeldDamage(p), 0.4f), 72f, MathHelper.Pi);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.FragmentStardust, 5).AddTile<RuneEtcher>().Register();
		}
	}
}
