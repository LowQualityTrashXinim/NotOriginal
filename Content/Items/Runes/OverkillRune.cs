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
	/// <summary>Damage beyond what it took to kill splashes onto nearby enemies.</summary>
	public class OverkillRune : Rune
	{
		public override int Tier => 2;

		public override void OnKill(Player p, NPC target, Projectile proj, int dmg, RuneState st) {
			int over = System.Math.Max(10, -target.life);
			Burst(p, target.Center, 3f, over, W5Style.Fire);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ModContent.ItemType<EmberBronze>(), 2).AddIngredient(ItemID.Obsidian, 5).AddTile<RuneEtcher>().Register();
		}
	}
}
