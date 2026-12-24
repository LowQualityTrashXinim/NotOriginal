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
	/// <summary>Hits heal 1.5% of the damage dealt (at most once per second).</summary>
	public class VampireRune : Rune
	{
		public override int Tier => 4;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			var s = p.ModPlayerStats();
			s.LifeSteal += 0.015f;
			s.LifeSteal.Flat += 0.01f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ModContent.ItemType<FleshboundSinew>(), 3).AddIngredient(ItemID.SoulofNight, 3).AddTile<RuneEtcher>().Register();
		}
	}
}
