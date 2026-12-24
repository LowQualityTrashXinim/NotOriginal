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
	/// <summary>Echo of the Wand of Sparking: While attacking, fires a spark at your cursor every 0.333333s (25% weapon damage).</summary>
	public class WandofSparkingRune : ItemEchoRune
	{
		protected override int EchoItem => ItemID.WandofSparking;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 20)) Fire(p, ProjectileID.WandOfSparkingSpark, p.MountedCenter, Aim(p) * 8f, Pct(HeldDamage(p), 0.25f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.Torch, 20).AddRecipeGroup(RecipeGroupID.Wood, 10).AddTile<RuneEtcher>().Register();
		}
	}
}
