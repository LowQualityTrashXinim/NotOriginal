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
	/// <summary>Echo of the Enchanted Boomerang: While attacking, fires an enchanted boomerang at your cursor every 1.33333s (70% weapon damage).</summary>
	public class EnchantedBoomerangRune : ItemEchoRune
	{
		protected override int EchoItem => ItemID.EnchantedBoomerang;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 80)) Fire(p, ProjectileID.EnchantedBoomerang, p.MountedCenter, Aim(p) * 11f, Pct(HeldDamage(p), 0.7f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.FallenStar, 2).AddRecipeGroup(RecipeGroupID.Wood, 10).AddTile<RuneEtcher>().Register();
		}
	}
}
