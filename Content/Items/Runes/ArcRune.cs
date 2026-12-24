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
	/// <summary>Melee swings that hit send a slash wave onward (50% damage).</summary>
	public class ArcRune : Rune
	{
		public override int Tier => 3;

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (proj != null) return;
			Vector2 d = (target.Center - p.Center).SafeNormalize(Vector2.UnitX);
			Beam(p, target.Center, target.Center + d * 180f, Pct(dmg, 0.5f), W5Style.Steel);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.SoulofMight, 3).AddTile<RuneEtcher>().Register();
		}
	}
}
