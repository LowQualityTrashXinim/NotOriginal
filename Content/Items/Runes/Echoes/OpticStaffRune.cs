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
	/// <summary>Echo of the Optic Staff: While attacking, fires a retina laser at your cursor every 0.333333s (30% weapon damage).</summary>
	public class OpticStaffRune : ItemEchoRune
	{
		public override int Tier => 4;
		protected override int EchoItem => ItemID.OpticStaff;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 20)) Fire(p, ProjectileID.MiniRetinaLaser, p.MountedCenter, Aim(p) * 14f, Pct(HeldDamage(p), 0.3f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.SoulofSight, 4).AddTile<RuneEtcher>().Register();
		}
	}
}
