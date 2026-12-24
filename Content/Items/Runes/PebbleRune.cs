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
	/// <summary>Hits have a 20% chance to fling 2 pebbles at nearby enemies (30% damage).</summary>
	public class PebbleRune : Rune
	{

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (!Roll(0.2f)) return;
			foreach (NPC n in Near(target.Center, 18f, target.whoAmI).GetRange(0, System.Math.Min(2, Near(target.Center, 18f, target.whoAmI).Count))) Bolt(p, target.Center, n.Center, Pct(dmg, 0.3f), W5Style.Sand, 2, 10f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.StoneBlock, 30).AddTile<RuneEtcher>().Register();
		}
	}
}
