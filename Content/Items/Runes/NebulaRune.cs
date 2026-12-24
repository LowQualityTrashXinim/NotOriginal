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
	/// <summary>Kills have a 30% chance to give +15% damage for 5 seconds.</summary>
	public class NebulaRune : Rune
	{
		public override int Tier => 5;

		public override void OnKill(Player p, NPC target, Projectile proj, int dmg, RuneState st) {
			if (Roll(0.3f)) st.A = 300;
		}

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (st.A > 0) st.A--;
		}

		public override void ModifyDamage(Player p, Item weapon, ref StatModifier damage, RuneState st) {
			if (st.A > 0) damage += 0.15f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.FragmentNebula, 5).AddTile<RuneEtcher>().Register();
		}
	}
}
