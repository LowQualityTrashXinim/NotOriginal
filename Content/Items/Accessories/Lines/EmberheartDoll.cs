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
	/// <summary>Emberheart Doll, made from the Candlewax Doll: everything it does, stronger, and more.</summary>
	public class EmberheartDoll : CandlewaxDoll
	{
		protected override int Tier => 3;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Reach, 0.1f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 2f, () => Kit.Nova(p, Kit.Power(p, 3, 0.7f, W5Style.Fire, Affliction.Burn, 1), 8f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<CandlewaxDoll>().AddIngredient(ItemID.LivingFireBlock, 15).AddIngredient(ItemID.SoulofFlight, 6).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
