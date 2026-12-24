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
	/// <summary>Echo of the Imp Staff: While attacking, fires an imp fireball at your cursor every 0.583333s (40% weapon damage).</summary>
	public class ImpStaffRune : ItemEchoRune
	{
		public override int Tier => 2;
		protected override int EchoItem => ItemID.ImpStaff;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 35)) Fire(p, ProjectileID.ImpFireball, p.MountedCenter, Aim(p) * 10f, Pct(HeldDamage(p), 0.4f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.HellstoneBar, 4).AddTile<RuneEtcher>().Register();
		}
	}
}
