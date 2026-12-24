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
	/// <summary>Getting hit fires 6 needles around you for 60% of your weapon damage.</summary>
	public class NeedleRune : Rune
	{

		public override void OnHurt(Player p, Player.HurtInfo info, RuneState st) {
			for (int i = 0; i < 6; i++) Bolt(p, p.Center, p.Center + (MathHelper.TwoPi * i / 6f).ToRotationVector2(), Pct(HeldDamage(p), 0.6f), W5Style.Leaf, 0, 9f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.Cactus, 15).AddIngredient(ItemID.Stinger, 1).AddTile<RuneEtcher>().Register();
		}
	}
}
