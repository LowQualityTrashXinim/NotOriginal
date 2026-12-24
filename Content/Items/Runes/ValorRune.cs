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
	/// <summary>After getting hit, your next hit within 3 seconds deals 60% more.</summary>
	public class ValorRune : Rune
	{
		public override int Tier => 3;

		public override void OnHurt(Player p, Player.HurtInfo info, RuneState st) {
			st.A = 180;
		}

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (st.A > 0) st.A--;
		}

		public override void ModifyHit(Player p, NPC target, Projectile proj, ref NPC.HitModifiers m, RuneState st) {
			if (st.A > 0) {
				m.SourceDamage += 0.6f;
				st.A = 0;
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ModContent.ItemType<ValorShard>(), 3).AddTile<RuneEtcher>().Register();
		}
	}
}
