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
	/// <summary>Echo of the Shadowbeam Staff: While attacking, fires a bouncing shadowbeam at your cursor every 0.666667s (50% weapon damage).</summary>
	public class ShadowbeamStaffRune : ItemEchoRune
	{
		public override int Tier => 4;
		protected override int EchoItem => ItemID.ShadowbeamStaff;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 40)) Fire(p, ProjectileID.ShadowBeamFriendly, p.MountedCenter, Aim(p) * 8f, Pct(HeldDamage(p), 0.5f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.Ectoplasm, 2).AddIngredient(ItemID.SoulofNight, 3).AddTile<RuneEtcher>().Register();
		}
	}
}
