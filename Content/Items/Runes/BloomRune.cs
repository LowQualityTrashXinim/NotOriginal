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
	/// <summary>Kills heal 2% of your maximum life.</summary>
	public class BloomRune : Rune
	{
		public override int Tier => 3;

		public override void OnKill(Player p, NPC target, Projectile proj, int dmg, RuneState st) {
			p.Heal(System.Math.Max(1, p.statLifeMax2 / 50));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ModContent.ItemType<BulbPetal>(), 3).AddTile<RuneEtcher>().Register();
		}
	}
}
