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
	/// <summary>Echo of the Razorblade Typhoon: While attacking, fires a typhoon at your cursor every 0.833333s (60% weapon damage).</summary>
	public class RazorbladeTyphoonRune : ItemEchoRune
	{
		public override int Tier => 5;
		protected override int EchoItem => ItemID.RazorbladeTyphoon;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 50)) Fire(p, ProjectileID.Typhoon, p.MountedCenter, Aim(p) * 8f, Pct(HeldDamage(p), 0.6f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.FishronWings, 1).AddIngredient(ItemID.Ectoplasm, 2).AddTile<RuneEtcher>().Register();
		}
	}
}
