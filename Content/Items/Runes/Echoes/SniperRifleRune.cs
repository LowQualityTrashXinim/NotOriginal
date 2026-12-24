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
	/// <summary>Echo of the Sniper Rifle: While attacking, fires a sniper round at your cursor every 1.5s (150% weapon damage).</summary>
	public class SniperRifleRune : ItemEchoRune
	{
		public override int Tier => 4;
		protected override int EchoItem => ItemID.SniperRifle;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 90)) Fire(p, ProjectileID.BulletHighVelocity, p.MountedCenter, Aim(p) * 20f, Pct(HeldDamage(p), 1.5f));
			p.GetCritChance(DamageClass.Ranged) += 6f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.ShroomiteBar, 2).AddIngredient(ItemID.IllegalGunParts, 1).AddTile<RuneEtcher>().Register();
		}
	}
}
