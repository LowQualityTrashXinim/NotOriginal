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
	/// <summary>Kills drop half again as many coins.</summary>
	public class GildedRune : Rune
	{
		public override int Tier => 4;

		public override void OnKill(Player p, NPC target, Projectile proj, int dmg, RuneState st) {
			if (target.value > 0f) Item.NewItem(Src(p), target.Hitbox, ItemID.CopperCoin, System.Math.Max(1, (int)(target.value * 0.5f)));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddRecipeGroup("NotOriginal:GoldBar", 8).AddIngredient(ModContent.ItemType<PharaohsGilt>(), 1).AddTile<RuneEtcher>().Register();
		}
	}
}
