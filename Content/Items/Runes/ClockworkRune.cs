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
	/// <summary>Every 10th hit fires 4 gears in a cross (50% damage).</summary>
	public class ClockworkRune : Rune
	{
		public override int Tier => 3;

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (++st.A % 10 != 0) return;
			for (int i = 0; i < 4; i++) Bolt(p, target.Center, target.Center + (MathHelper.PiOver2 * i).ToRotationVector2(), Pct(dmg, 0.5f), W5Style.Brass, 0, 12f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ModContent.ItemType<CogAlloy>(), 3).AddTile<RuneEtcher>().Register();
		}
	}
}
