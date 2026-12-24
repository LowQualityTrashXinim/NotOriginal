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
	/// <summary>Echo of the Staff of the Frost Hydra: While attacking, fires a frost blast at your cursor every 0.5s (45% weapon damage).</summary>
	public class StaffoftheFrostHydraRune : ItemEchoRune
	{
		public override int Tier => 5;
		protected override int EchoItem => ItemID.StaffoftheFrostHydra;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 30)) Fire(p, ProjectileID.FrostBlastFriendly, p.MountedCenter, Aim(p) * 12f, Pct(HeldDamage(p), 0.45f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.FrostCore, 2).AddIngredient(ItemID.Ectoplasm, 2).AddTile<RuneEtcher>().Register();
		}
	}
}
