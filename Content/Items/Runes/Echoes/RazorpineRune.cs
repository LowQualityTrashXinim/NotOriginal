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
	/// <summary>Echo of the Razorpine: While attacking, fires a pine needle at your cursor every 0.133333s (18% weapon damage).</summary>
	public class RazorpineRune : ItemEchoRune
	{
		public override int Tier => 5;
		protected override int EchoItem => ItemID.Razorpine;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 8)) Fire(p, ProjectileID.PineNeedleFriendly, p.MountedCenter, Aim(p) * 12f, Pct(HeldDamage(p), 0.18f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.BorealWood, 20).AddIngredient(ItemID.Present, 1).AddTile<RuneEtcher>().Register();
		}
	}
}
