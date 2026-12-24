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
	/// <summary>25% chance not to use ammo; 20% less mana cost.</summary>
	public class InfinityRune : Rune
	{
		public override int Tier => 5;

		public override bool SaveAmmo(Player p, Item weapon, RuneState st) {
			return Main.rand.NextFloat() < 0.25f;
		}

		public override void ManaCost(Player p, Item weapon, ref float reduce, ref float mult, RuneState st) {
			mult *= 0.8f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.LunarBar, 3).AddIngredient(ModContent.ItemType<StarlitPlume>(), 2).AddTile<RuneEtcher>().Register();
		}
	}
}
