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
	/// <summary>Echo of the Boomstick: While attacking, fires a spray of pellets every 1.16667s (25% weapon damage each).</summary>
	public class BoomstickRune : ItemEchoRune
	{
		protected override int EchoItem => ItemID.Boomstick;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 70)) Fan(p, ProjectileID.Bullet, p.MountedCenter, Aim(p), 4, 0.25f, 11f, Pct(HeldDamage(p), 0.25f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ModContent.ItemType<Heartwood>(), 2).AddRecipeGroup(RecipeGroupID.IronBar, 3).AddTile<RuneEtcher>().Register();
		}
	}
}
