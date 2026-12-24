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
	/// <summary>Echo of the Diamond Staff: While attacking, fires a diamond bolt at your cursor every 0.416667s (50% weapon damage).</summary>
	public class DiamondStaffRune : ItemEchoRune
	{
		protected override int EchoItem => ItemID.DiamondStaff;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 25)) Fire(p, ProjectileID.DiamondBolt, p.MountedCenter, Aim(p) * 12f, Pct(HeldDamage(p), 0.5f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.Diamond, 6).AddTile<RuneEtcher>().Register();
		}
	}
}
