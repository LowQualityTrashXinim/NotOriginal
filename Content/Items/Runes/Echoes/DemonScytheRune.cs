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
	/// <summary>Echo of the Demon Scythe: While attacking, fires a demon scythe at your cursor every 1.16667s (80% weapon damage).</summary>
	public class DemonScytheRune : ItemEchoRune
	{
		public override int Tier => 2;
		protected override int EchoItem => ItemID.DemonScythe;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 70)) Fire(p, ProjectileID.DemonScythe, p.MountedCenter, Aim(p) * 3f, Pct(HeldDamage(p), 0.8f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.Book, 1).AddRecipeGroup("NotOriginal:EvilBar", 3).AddTile<RuneEtcher>().Register();
		}
	}
}
