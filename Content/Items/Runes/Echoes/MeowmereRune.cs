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
	/// <summary>Echo of the Meowmere: While attacking, fires a bouncing cat at your cursor every 0.666667s (60% weapon damage).</summary>
	public class MeowmereRune : ItemEchoRune
	{
		public override int Tier => 5;
		protected override int EchoItem => ItemID.Meowmere;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 40)) Fire(p, ProjectileID.Meowmere, p.MountedCenter, Aim(p) * 12f, Pct(HeldDamage(p), 0.6f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.LunarBar, 3).AddIngredient(ItemID.Bunny, 1).AddTile<RuneEtcher>().Register();
		}
	}
}
