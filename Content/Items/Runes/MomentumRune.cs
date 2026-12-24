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
	/// <summary>Each hit within a second of the last adds +3% damage, up to +30%.</summary>
	public class MomentumRune : Rune
	{
		public override int Tier => 2;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (st.B > 0) st.B--;
			else st.A = 0;
		}

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			st.A = System.Math.Min(10, st.A + 1);
			st.B = 60;
		}

		public override void ModifyDamage(Player p, Item weapon, ref StatModifier damage, RuneState st) {
			damage += 0.03f * st.A;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ModContent.ItemType<Loamhide>(), 2).AddIngredient(ItemID.Feather, 3).AddTile<RuneEtcher>().Register();
		}
	}
}
