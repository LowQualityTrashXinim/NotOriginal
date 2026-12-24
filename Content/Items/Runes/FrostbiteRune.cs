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
	/// <summary>Hits have a 25% chance to inflict Frostbite.</summary>
	public class FrostbiteRune : Rune
	{
		public override int Tier => 3;

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (Roll(0.25f)) target.AddBuff(BuffID.Frostburn2, 240);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.FrostCore, 1).AddIngredient(ItemID.IceBlock, 20).AddTile<RuneEtcher>().Register();
		}
	}
}
