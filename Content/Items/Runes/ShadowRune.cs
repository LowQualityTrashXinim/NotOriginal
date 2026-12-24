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
	/// <summary>Critical hits slash through the enemy with a shadow blade (60% damage).</summary>
	public class ShadowRune : Rune
	{
		public override int Tier => 2;

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (!hit.Crit) return;
			Vector2 d = (target.Center - p.Center).SafeNormalize(Vector2.UnitX) * 90f;
			Beam(p, target.Center - d, target.Center + d, Pct(dmg, 0.6f), W5Style.Void);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.Obsidian, 8).AddIngredient(ModContent.ItemType<ShadowAntler>(), 1).AddTile<RuneEtcher>().Register();
		}
	}
}
