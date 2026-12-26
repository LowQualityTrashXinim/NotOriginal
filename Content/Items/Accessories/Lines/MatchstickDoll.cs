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
	/// <summary>Every 2.6s, releases a fire blast around you, dealing 9 damage within 5 tiles.</summary>
	public class MatchstickDoll : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 1;

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 2.6f, () => Kit.Nova(p, Kit.Power(p, 1, 0.7f, W5Style.Fire), 5f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Fireblossom, 3).AddIngredient(ItemID.Cobweb, 30).AddTile(TileID.Anvils).Register();
		}
	}
}
