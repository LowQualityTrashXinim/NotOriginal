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
	/// <summary>Echo of the Space Gun: While attacking, fires a laser at your cursor every 0.3s (25% weapon damage).</summary>
	public class SpaceGunRune : ItemEchoRune
	{
		public override int Tier => 2;
		protected override int EchoItem => ItemID.SpaceGun;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 18)) Fire(p, ProjectileID.GreenLaser, p.MountedCenter, Aim(p) * 14f, Pct(HeldDamage(p), 0.25f));
			p.manaCost -= 0.1f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.MeteoriteBar, 4).AddTile<RuneEtcher>().Register();
		}
	}
}
