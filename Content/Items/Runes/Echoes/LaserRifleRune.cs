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
	/// <summary>Echo of the Laser Rifle: While attacking, fires a laser at your cursor every 0.266667s (25% weapon damage).</summary>
	public class LaserRifleRune : ItemEchoRune
	{
		public override int Tier => 3;
		protected override int EchoItem => ItemID.LaserRifle;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 16)) Fire(p, ProjectileID.PurpleLaser, p.MountedCenter, Aim(p) * 15f, Pct(HeldDamage(p), 0.25f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.SoulofSight, 2).AddIngredient(ItemID.Wire, 10).AddTile<RuneEtcher>().Register();
		}
	}
}
