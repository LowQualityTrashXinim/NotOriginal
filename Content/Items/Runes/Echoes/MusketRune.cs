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
	/// <summary>Echo of the Musket: While attacking, fires a musket ball at your cursor every 0.833333s (60% weapon damage).</summary>
	public class MusketRune : ItemEchoRune
	{
		protected override int EchoItem => ItemID.Musket;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 50)) Fire(p, ProjectileID.BulletHighVelocity, p.MountedCenter, Aim(p) * 16f, Pct(HeldDamage(p), 0.6f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddRecipeGroup("NotOriginal:EvilBar", 3).AddTile<RuneEtcher>().Register();
		}
	}
}
