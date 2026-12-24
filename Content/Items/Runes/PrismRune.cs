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
	/// <summary>Critical hits split into 3 beams to nearby enemies (40% damage).</summary>
	public class PrismRune : Rune
	{
		public override int Tier => 3;

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (!hit.Crit) return;
			foreach (NPC n in Near(target.Center, 22f, target.whoAmI).GetRange(0, System.Math.Min(3, Near(target.Center, 22f, target.whoAmI).Count))) Beam(p, target.Center, n.Center, Pct(dmg, 0.4f), W5Style.Light);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ModContent.ItemType<PrismShard>(), 3).AddTile<RuneEtcher>().Register();
		}
	}
}
