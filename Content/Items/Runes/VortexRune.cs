using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Common.Utils;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Tiles;

namespace NotOriginal.Content.Items.Runes
{
	/// <summary>Projectile hits have a 25% chance to release 2 homing sparks (50% damage).</summary>
	public class VortexRune : Rune
	{
		public override int Tier => 5;

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (proj == null || !Roll(0.25f)) return;
			for (int i = 0; i < 2; i++) Bolt(p, target.Center, target.Center + Main.rand.NextVector2Unit() * 40f, Pct(dmg, 0.5f), W5Style.Electric, 1, 10f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.FragmentVortex, 5).AddTile<RuneEtcher>().Register();
		}
	}
}
