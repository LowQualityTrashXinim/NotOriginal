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
	/// <summary>Echo of the True Night's Edge: While attacking, fires a night beam at your cursor every 0.833333s (70% weapon damage).</summary>
	public class TrueNightsEdgeRune : ItemEchoRune
	{
		public override int Tier => 4;
		protected override int EchoItem => ItemID.TrueNightsEdge;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 50)) Fire(p, ProjectileID.NightBeam, p.MountedCenter, Aim(p) * 12f, Pct(HeldDamage(p), 0.7f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.SoulofNight, 5).AddIngredient(ItemID.SoulofFright, 2).AddTile<RuneEtcher>().Register();
		}
	}
}
