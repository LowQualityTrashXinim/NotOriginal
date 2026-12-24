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
	/// <summary>Kills have a 15% chance to drop extra coins.</summary>
	public class FortuneRune : Rune
	{

		public override void OnKill(Player p, NPC target, Projectile proj, int dmg, RuneState st) {
			if (Roll(0.15f) && target.value > 0f) Item.NewItem(Src(p), target.Hitbox, ItemID.CopperCoin, System.Math.Max(1, (int)(target.value * 0.5f)));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.GoldCoin, 1).AddTile<RuneEtcher>().Register();
		}
	}
}
