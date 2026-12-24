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
	/// <summary>Hits have a 25% chance to slow enemies for 2 seconds.</summary>
	public class GelRune : Rune
	{
		public override int Tier => 2;

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (!Boss(target) && Roll(0.25f)) target.AddBuff(BuffID.Slow, 120);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.Gel, 30).AddIngredient(ItemID.PinkGel, 5).AddTile<RuneEtcher>().Register();
		}
	}
}
