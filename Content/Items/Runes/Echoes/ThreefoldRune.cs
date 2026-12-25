using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Tiles;

namespace NotOriginal.Content.Items.Runes.Echoes
{
	/// <summary>Threefold Rune (inspired by the Trimarang): While attacking, fires three boomerangs every 2s (40% weapon damage each).</summary>
	public class ThreefoldRune : Rune
	{
		public override int Tier => 2;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 120)) Fan(p, ProjectileID.Trimarang, p.MountedCenter, Aim(p), 3, 0.3f, 10f, Pct(HeldDamage(p), 0.4f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddRecipeGroup(RecipeGroupID.Wood, 15).AddIngredient(ItemID.IceBlock, 10).AddIngredient(ItemID.Stinger, 2).AddTile<RuneEtcher>().Register();
		}
	}
}
