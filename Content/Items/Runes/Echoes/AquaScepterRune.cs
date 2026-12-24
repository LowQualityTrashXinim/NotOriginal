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
	/// <summary>Echo of the Aqua Scepter: While attacking, fires a water stream at your cursor every 0.133333s (12% weapon damage).</summary>
	public class AquaScepterRune : ItemEchoRune
	{
		public override int Tier => 2;
		protected override int EchoItem => ItemID.AquaScepter;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 8)) Fire(p, ProjectileID.WaterStream, p.MountedCenter, Aim(p) * 12f, Pct(HeldDamage(p), 0.12f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.WaterBucket, 1).AddIngredient(ItemID.Coral, 3).AddTile<RuneEtcher>().Register();
		}
	}
}
