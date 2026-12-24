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
	/// <summary>Echo of the Bubble Gun: While attacking, fires a bubble at your cursor every 0.166667s (20% weapon damage).</summary>
	public class BubbleGunRune : ItemEchoRune
	{
		public override int Tier => 5;
		protected override int EchoItem => ItemID.BubbleGun;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 10)) Fire(p, ProjectileID.Bubble, p.MountedCenter, Aim(p) * 9f, Pct(HeldDamage(p), 0.2f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.FishronWings, 1).AddTile<RuneEtcher>().Register();
		}
	}
}
