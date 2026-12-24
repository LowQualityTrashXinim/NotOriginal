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
	/// <summary>Echo of the Hornet Staff: While attacking, fires a hornet stinger at your cursor every 0.416667s (30% weapon damage).</summary>
	public class HornetStaffRune : ItemEchoRune
	{
		public override int Tier => 2;
		protected override int EchoItem => ItemID.HornetStaff;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 25)) Fire(p, ProjectileID.HornetStinger, p.MountedCenter, Aim(p) * 12f, Pct(HeldDamage(p), 0.3f));
			p.GetDamage(DamageClass.Summon) += 0.05f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.BeeWax, 3).AddIngredient(ItemID.Stinger, 3).AddTile<RuneEtcher>().Register();
		}
	}
}
