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
	/// <summary>Projectile hits have a 25% chance to split into 3 lunar shards (35% damage).</summary>
	public class LunarRune : Rune
	{
		public override int Tier => 5;

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (proj == null || !Roll(0.25f)) return;
			for (int i = 0; i < 3; i++) Bolt(p, target.Center, target.Center + Main.rand.NextVector2Unit() * 40f, Pct(dmg, 0.35f), W5Style.Lunar, 0, 11f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.LunarBar, 3).AddIngredient(ItemID.FragmentNebula, 2).AddTile<RuneEtcher>().Register();
		}
	}
}
