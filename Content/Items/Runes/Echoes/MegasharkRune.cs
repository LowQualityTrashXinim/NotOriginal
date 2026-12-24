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
	/// <summary>Echo of the Megashark: While attacking, fires a bullet at your cursor every 0.1s (18% weapon damage).</summary>
	public class MegasharkRune : ItemEchoRune
	{
		public override int Tier => 3;
		protected override int EchoItem => ItemID.Megashark;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 6)) Fire(p, ProjectileID.Bullet, p.MountedCenter, Aim(p) * 14f, Pct(HeldDamage(p), 0.18f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.SoulofMight, 3).AddIngredient(ItemID.IllegalGunParts, 1).AddTile<RuneEtcher>().Register();
		}
	}
}
