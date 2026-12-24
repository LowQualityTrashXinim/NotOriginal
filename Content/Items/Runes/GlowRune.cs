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
	/// <summary>Lights up the area around you; +4% critical strike chance.</summary>
	public class GlowRune : Rune
	{

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			Lighting.AddLight(p.Center, 0.9f, 0.85f, 0.6f);
		}

		public override void ModifyCrit(Player p, Item weapon, ref float crit, RuneState st) {
			crit += 4f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.Torch, 20).AddIngredient(ItemID.Gel, 5).AddTile<RuneEtcher>().Register();
		}
	}
}
