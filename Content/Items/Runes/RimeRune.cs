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
	/// <summary>Kills freeze non-boss enemies within 6 tiles for 1 second.</summary>
	public class RimeRune : Rune
	{
		public override int Tier => 3;

		public override void OnKill(Player p, NPC target, Projectile proj, int dmg, RuneState st) {
			foreach (NPC n in Near(target.Center, 6f)) if (!Boss(n)) Status(n).root = System.Math.Max(Status(n).root, 60);
			Dusts(target.Center, DustID.IceTorch, 20, 5f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ModContent.ItemType<RimeShard>(), 3).AddTile<RuneEtcher>().Register();
		}
	}
}
