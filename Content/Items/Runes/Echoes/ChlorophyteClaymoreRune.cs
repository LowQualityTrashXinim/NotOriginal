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
	/// <summary>Echo of the Chlorophyte Claymore: While attacking, fires a chlorophyte orb at your cursor every 0.75s (60% weapon damage).</summary>
	public class ChlorophyteClaymoreRune : ItemEchoRune
	{
		public override int Tier => 4;
		protected override int EchoItem => ItemID.ChlorophyteClaymore;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 45)) Fire(p, ProjectileID.ChlorophyteOrb, p.MountedCenter, Aim(p) * 9f, Pct(HeldDamage(p), 0.6f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.ChlorophyteBar, 5).AddTile<RuneEtcher>().Register();
		}
	}
}
