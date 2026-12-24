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
	/// <summary>Hits have a 5% chance to tear 8 blank lines around the enemy (150% damage).</summary>
	public class UnwrittenRune : Rune
	{
		public override int Tier => 5;

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (!Roll(0.05f)) return;
			for (int i = 0; i < 8; i++) {
				Vector2 d = (MathHelper.TwoPi * i / 8f).ToRotationVector2() * 140f;
				Beam(p, target.Center + d, target.Center - d * 0.2f, Pct(dmg, 1.5f), W5Style.Ink);
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ModContent.ItemType<OriginFragment>(), 2).AddIngredient(ModContent.ItemType<EldritchSigil>(), 2).AddTile<RuneEtcher>().Register();
		}
	}
}
