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
	/// <summary>Kills explode (100% damage).</summary>
	public class SupernovaRune : Rune
	{
		public override int Tier => 5;

		public override void OnKill(Player p, NPC target, Projectile proj, int dmg, RuneState st) {
			Burst(p, target.Center, 5f, dmg, W5Style.Fire);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.FragmentSolar, 3).AddIngredient(ItemID.FragmentStardust, 3).AddTile<RuneEtcher>().Register();
		}
	}
}
