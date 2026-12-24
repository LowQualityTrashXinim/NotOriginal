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
	/// <summary>Echo of the Crystal Storm: While attacking, fires a crystal shard at your cursor every 0.133333s (15% weapon damage).</summary>
	public class CrystalStormRune : ItemEchoRune
	{
		public override int Tier => 3;
		protected override int EchoItem => ItemID.CrystalStorm;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 8)) Fire(p, ProjectileID.CrystalStorm, p.MountedCenter, Aim(p) * 10f, Pct(HeldDamage(p), 0.15f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.CrystalShard, 8).AddTile<RuneEtcher>().Register();
		}
	}
}
