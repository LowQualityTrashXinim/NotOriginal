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
	/// <summary>Hits have a 20% chance to release a bee.</summary>
	public class HiveRune : Rune
	{
		public override int Tier => 2;

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (Mine(p) && Roll(0.2f)) Projectile.NewProjectile(Src(p), target.Center, Main.rand.NextVector2Circular(4f, 4f), p.beeType(), p.beeDamage(Pct(dmg, 0.4f)), 0f, p.whoAmI);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.BeeWax, 3).AddIngredient(ItemID.Hive, 10).AddTile<RuneEtcher>().Register();
		}
	}
}
