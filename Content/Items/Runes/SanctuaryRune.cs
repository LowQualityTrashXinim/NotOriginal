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
	/// <summary>+1 life regeneration, +2 more while standing still.</summary>
	public class SanctuaryRune : Rune
	{
		public override int Tier => 4;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			p.lifeRegen += 2;
			if (p.velocity.LengthSquared() < 0.01f) p.lifeRegen += 4;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.HallowedBar, 3).AddIngredient(ModContent.ItemType<BloomCore>(), 1).AddTile<RuneEtcher>().Register();
		}
	}
}
