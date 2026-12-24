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
	/// <summary>Kills have a 25% chance to release a homing soul (80% damage).</summary>
	public class ReaperRune : Rune
	{
		public override int Tier => 4;

		public override void OnKill(Player p, NPC target, Projectile proj, int dmg, RuneState st) {
			if (Roll(0.25f)) Bolt(p, target.Center, target.Center + Main.rand.NextVector2Unit() * 40f, Pct(dmg, 0.8f), W5Style.Void, 1, 9f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.Ectoplasm, 3).AddIngredient(ItemID.SoulofNight, 3).AddTile<RuneEtcher>().Register();
		}
	}
}
