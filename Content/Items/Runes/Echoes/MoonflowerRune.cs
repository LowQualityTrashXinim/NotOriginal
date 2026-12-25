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
	/// <summary>Moonflower Rune (inspired by the Abigail's Flower): +12% damage at night.</summary>
	public class MoonflowerRune : Rune
	{

		public override void ModifyDamage(Player p, Item weapon, ref StatModifier damage, RuneState st) {
			if (!Main.dayTime) damage += 0.12f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.Daybloom, 3).AddIngredient(ItemID.Bone, 5).AddTile<RuneEtcher>().Register();
		}
	}
}
