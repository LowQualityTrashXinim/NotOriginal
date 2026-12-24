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
	/// <summary>Echo of the Ballista Rod: While attacking, fires a ballista bolt at your cursor every 1s (80% weapon damage).</summary>
	public class DD2BallistraTowerT1PopperRune : ItemEchoRune
	{
		public override int Tier => 3;
		protected override int EchoItem => ItemID.DD2BallistraTowerT1Popper;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 60)) Fire(p, ProjectileID.DD2BallistraProj, p.MountedCenter, Aim(p) * 16f, Pct(HeldDamage(p), 0.8f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.DefenderMedal, 5).AddRecipeGroup(RecipeGroupID.Wood, 10).AddTile<RuneEtcher>().Register();
		}
	}
}
