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
	/// <summary>Echo of the Nail Gun: While attacking, fires an explosive nail at your cursor every 0.416667s (40% weapon damage).</summary>
	public class NailGunRune : ItemEchoRune
	{
		public override int Tier => 4;
		protected override int EchoItem => ItemID.NailGun;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 25)) Fire(p, ProjectileID.Nail, p.MountedCenter, Aim(p) * 13f, Pct(HeldDamage(p), 0.4f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.Nail, 30).AddTile<RuneEtcher>().Register();
		}
	}
}
