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
	/// <summary>Echo of the Frost Staff: While attacking, fires a frost bolt at your cursor every 0.5s (40% weapon damage).</summary>
	public class FrostStaffRune : ItemEchoRune
	{
		public override int Tier => 3;
		protected override int EchoItem => ItemID.FrostStaff;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 30)) Fire(p, ProjectileID.FrostBoltStaff, p.MountedCenter, Aim(p) * 11f, Pct(HeldDamage(p), 0.4f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.FrostCore, 1).AddIngredient(ItemID.IceBlock, 20).AddTile<RuneEtcher>().Register();
		}
	}
}
