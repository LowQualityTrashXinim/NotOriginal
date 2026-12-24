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
	/// <summary>Hits heal 1 life (twice a second at most) and may release a homing spirit (50% damage).</summary>
	public class SpectralRune : Rune
	{
		public override int Tier => 4;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (st.A > 0) st.A--;
		}

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (st.A == 0) {
				p.Heal(1);
				st.A = 30;
			}
			if (Roll(0.08f)) Bolt(p, p.Center, target.Center, Pct(dmg, 0.5f), W5Style.Void, 1, 9f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.Ectoplasm, 4).AddTile<RuneEtcher>().Register();
		}
	}
}
