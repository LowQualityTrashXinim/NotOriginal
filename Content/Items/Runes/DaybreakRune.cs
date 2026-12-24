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
	/// <summary>Hits have a 20% chance to stick a burning spear into the enemy (Daybreak).</summary>
	public class DaybreakRune : Rune
	{
		public override int Tier => 3;

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (Roll(0.2f)) target.AddBuff(BuffID.Daybreak, 180);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.SoulofLight, 3).AddIngredient(ItemID.HellstoneBar, 3).AddTile<RuneEtcher>().Register();
		}
	}
}
