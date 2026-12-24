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
	/// <summary>Echo of the Night's Edge: While attacking, fires a night slash at your cursor every 1s (60% weapon damage).</summary>
	public class NightsEdgeRune : ItemEchoRune
	{
		public override int Tier => 2;
		protected override int EchoItem => ItemID.NightsEdge;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 60)) Fire(p, ProjectileID.NightsEdge, p.MountedCenter, Aim(p) * 8f, Pct(HeldDamage(p), 0.6f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddRecipeGroup("NotOriginal:EvilBar", 3).AddIngredient(ItemID.HellstoneBar, 3).AddTile<RuneEtcher>().Register();
		}
	}
}
