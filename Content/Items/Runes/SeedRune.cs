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
	/// <summary>Hits have a 15% chance to scatter 3 thorny seeds (40% damage).</summary>
	public class SeedRune : Rune
	{
		public override int Tier => 4;

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (!Roll(0.15f)) return;
			for (int i = 0; i < 3; i++) Bolt(p, target.Center, target.Center + Main.rand.NextVector2Unit() * 40f, Pct(dmg, 0.4f), W5Style.Petal, 1, 8f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ModContent.ItemType<BloomCore>(), 2).AddIngredient(ItemID.ChlorophyteBar, 2).AddTile<RuneEtcher>().Register();
		}
	}
}
