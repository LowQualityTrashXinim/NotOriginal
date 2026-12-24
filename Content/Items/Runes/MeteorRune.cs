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
	/// <summary>Hits have a 15% chance to call a small meteor onto the enemy (70% damage).</summary>
	public class MeteorRune : Rune
	{
		public override int Tier => 2;

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (Roll(0.15f)) Bolt(p, target.Center + new Vector2(Main.rand.NextFloat(-120f, 120f), -560f), target.Center, Pct(dmg, 0.7f), W5Style.Fire, 3, 12f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.MeteoriteBar, 4).AddTile<RuneEtcher>().Register();
		}
	}
}
