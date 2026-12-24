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
	/// <summary>Echo of the Phoenix Blaster: While attacking, fires a phoenix shot at your cursor every 0.5s (35% weapon damage).</summary>
	public class PhoenixBlasterRune : ItemEchoRune
	{
		public override int Tier => 2;
		protected override int EchoItem => ItemID.PhoenixBlaster;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 30)) Fire(p, ProjectileID.BulletHighVelocity, p.MountedCenter, Aim(p) * 14f, Pct(HeldDamage(p), 0.35f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.HellstoneBar, 5).AddIngredient(ItemID.Feather, 2).AddTile<RuneEtcher>().Register();
		}
	}
}
