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
	/// <summary>Echo of the Minishark: While attacking, fires a bullet at your cursor every 0.133333s (15% weapon damage).</summary>
	public class MinisharkRune : ItemEchoRune
	{
		protected override int EchoItem => ItemID.Minishark;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 8)) Fire(p, ProjectileID.Bullet, p.MountedCenter, Aim(p) * 12f, Pct(HeldDamage(p), 0.15f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.IllegalGunParts, 1).AddTile<RuneEtcher>().Register();
		}
	}
}
