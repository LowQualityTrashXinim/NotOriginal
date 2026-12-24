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
	/// <summary>Echo of the Flameburst Rod: While attacking, fires a flameburst at your cursor every 0.666667s (45% weapon damage).</summary>
	public class DD2FlameburstTowerT1PopperRune : ItemEchoRune
	{
		public override int Tier => 3;
		protected override int EchoItem => ItemID.DD2FlameburstTowerT1Popper;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 40)) Fire(p, ProjectileID.DD2FlameBurstTowerT1Shot, p.MountedCenter, Aim(p) * 11f, Pct(HeldDamage(p), 0.45f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.DefenderMedal, 5).AddTile<RuneEtcher>().Register();
		}
	}
}
