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
	/// <summary>+25 barrier (soaks damage before your life).</summary>
	public class BulwarkRune : Rune
	{
		public override int Tier => 2;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			p.GetModPlayer<AegisPlayer>().barrierMax += 25f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ModContent.ItemType<Loamhide>(), 2).AddRecipeGroup(RecipeGroupID.IronBar, 5).AddTile<RuneEtcher>().Register();
		}
	}
}
