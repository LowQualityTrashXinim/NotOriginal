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
	/// <summary>Echo of the Bladed Glove: While attacking, fires a thrown knife at your cursor every 0.4s (30% weapon damage).</summary>
	public class BladedGloveRune : ItemEchoRune
	{
		protected override int EchoItem => ItemID.BladedGlove;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 24)) Fire(p, ProjectileID.ThrowingKnife, p.MountedCenter, Aim(p) * 6f, Pct(HeldDamage(p), 0.3f));
			p.GetAttackSpeed(DamageClass.Melee) += 0.06f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.Leather, 2).AddRecipeGroup(RecipeGroupID.IronBar, 3).AddTile<RuneEtcher>().Register();
		}
	}
}
