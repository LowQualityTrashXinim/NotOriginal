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
	/// <summary>Hits have a 25% chance to inflict Frostburn.</summary>
	public class FrostRune : Rune
	{

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (Roll(0.25f)) target.AddBuff(BuffID.Frostburn, 180);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.IceBlock, 15).AddIngredient(ItemID.Shiverthorn, 1).AddTile<RuneEtcher>().Register();
		}
	}
}
