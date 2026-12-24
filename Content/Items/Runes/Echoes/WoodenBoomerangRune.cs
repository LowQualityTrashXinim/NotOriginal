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
	/// <summary>Echo of the Wooden Boomerang: While attacking, fires a boomerang at your cursor every 1.5s (60% weapon damage).</summary>
	public class WoodenBoomerangRune : ItemEchoRune
	{
		protected override int EchoItem => ItemID.WoodenBoomerang;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 90)) Fire(p, ProjectileID.WoodenBoomerang, p.MountedCenter, Aim(p) * 10f, Pct(HeldDamage(p), 0.6f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddRecipeGroup(RecipeGroupID.Wood, 20).AddTile<RuneEtcher>().Register();
		}
	}
}
