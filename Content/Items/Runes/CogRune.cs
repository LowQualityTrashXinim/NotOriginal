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
	/// <summary>Two gears circle you and grind enemies (40% weapon damage).</summary>
	public class CogRune : Rune
	{
		public override int Tier => 4;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			Orbit(p, st, false, W5Style.Brass, Pct(HeldDamage(p), 0.4f), 64f, 0f);
			Orbit(p, st, true, W5Style.Brass, Pct(HeldDamage(p), 0.4f), 64f, MathHelper.Pi);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ModContent.ItemType<CogAlloy>(), 4).AddIngredient(ItemID.HallowedBar, 2).AddTile<RuneEtcher>().Register();
		}
	}
}
