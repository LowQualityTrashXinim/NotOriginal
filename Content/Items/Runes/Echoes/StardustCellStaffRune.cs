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
	/// <summary>Echo of the Stardust Cell Staff: While attacking, fires a stardust cell at your cursor every 0.333333s (35% weapon damage).</summary>
	public class StardustCellStaffRune : ItemEchoRune
	{
		public override int Tier => 5;
		protected override int EchoItem => ItemID.StardustCellStaff;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 20)) Fire(p, ProjectileID.StardustCellMinionShot, p.MountedCenter, Aim(p) * 12f, Pct(HeldDamage(p), 0.35f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.FragmentStardust, 5).AddTile<RuneEtcher>().Register();
		}
	}
}
