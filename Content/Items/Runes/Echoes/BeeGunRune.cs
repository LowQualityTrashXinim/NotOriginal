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
	/// <summary>Echo of the Bee Gun: While attacking, fires a bee at your cursor every 0.2s (20% weapon damage).</summary>
	public class BeeGunRune : ItemEchoRune
	{
		public override int Tier => 2;
		protected override int EchoItem => ItemID.BeeGun;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 12)) Fire(p, ProjectileID.Bee, p.MountedCenter, Aim(p) * 8f, Pct(HeldDamage(p), 0.2f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.BeeWax, 4).AddTile<RuneEtcher>().Register();
		}
	}
}
