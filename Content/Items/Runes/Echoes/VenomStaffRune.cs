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
	/// <summary>Echo of the Venom Staff: While attacking, fires a venom fang at your cursor every 0.416667s (35% weapon damage).</summary>
	public class VenomStaffRune : ItemEchoRune
	{
		public override int Tier => 4;
		protected override int EchoItem => ItemID.VenomStaff;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 25)) Fire(p, ProjectileID.VenomFang, p.MountedCenter, Aim(p) * 12f, Pct(HeldDamage(p), 0.35f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.VialofVenom, 4).AddTile<RuneEtcher>().Register();
		}
	}
}
