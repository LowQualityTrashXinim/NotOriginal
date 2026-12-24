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
	/// <summary>Hits have a 30% chance to inflict Shadowflame.</summary>
	public class ShadowflameRune : Rune
	{
		public override int Tier => 3;

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (Roll(0.3f)) target.AddBuff(BuffID.ShadowFlame, 240);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.SoulofNight, 3).AddIngredient(ModContent.ItemType<ShadowAntler>(), 1).AddTile<RuneEtcher>().Register();
		}
	}
}
