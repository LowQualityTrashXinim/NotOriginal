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
	/// <summary>Echo of the Poison Staff: While attacking, fires a poison fang at your cursor every 0.416667s (30% weapon damage).</summary>
	public class PoisonStaffRune : ItemEchoRune
	{
		public override int Tier => 3;
		protected override int EchoItem => ItemID.PoisonStaff;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 25)) Fire(p, ProjectileID.PoisonFang, p.MountedCenter, Aim(p) * 12f, Pct(HeldDamage(p), 0.3f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.Stinger, 5).AddIngredient(ItemID.SoulofNight, 2).AddTile<RuneEtcher>().Register();
		}
	}
}
