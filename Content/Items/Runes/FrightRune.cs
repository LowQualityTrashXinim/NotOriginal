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
	/// <summary>Critical hits terrify non-boss enemies for 1.5 seconds.</summary>
	public class FrightRune : Rune
	{
		public override int Tier => 4;

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (hit.Crit && !Boss(target)) Status(target).Fear(p.Center, 90);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.SoulofFright, 4).AddTile<RuneEtcher>().Register();
		}
	}
}
