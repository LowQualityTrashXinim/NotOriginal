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
	/// <summary>Hits chain lightning to 2 more enemies (35% damage), at most twice a second.</summary>
	public class ChainRune : Rune
	{
		public override int Tier => 3;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (st.A > 0) st.A--;
		}

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (st.A > 0) return;
			st.A = 30;
			Vector2 from = target.Center;
			int skip = target.whoAmI;
			for (int i = 0; i < 2; i++) {
				NPC n = Near(from, 16f, skip).Find(x => x.CanBeChasedBy());
				if (n == null) break;
				Beam(p, from, n.Center, Pct(dmg, 0.35f), W5Style.Electric);
				from = n.Center;
				skip = n.whoAmI;
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.SoulofLight, 3).AddIngredient(ItemID.Wire, 20).AddTile<RuneEtcher>().Register();
		}
	}
}
