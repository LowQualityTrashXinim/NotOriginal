using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.Accessories.Lines
{
	/// <summary>Candlewax Doll, made from the Matchstick Doll: everything it does, stronger, and more.</summary>
	public class CandlewaxDoll : MatchstickDoll
	{
		protected override int Tier => 2;

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 2.4f, () => Kit.Nova(p, Kit.Power(p, 2, 0.7f, W5Style.Fire, Affliction.Burn, 1), 6f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<MatchstickDoll>().AddIngredient(ItemID.HellstoneBar, 8).AddIngredient(ItemID.MeteoriteBar, 6).AddTile(TileID.Anvils).Register();
		}
	}
}
