using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.Accessories.LivingWeapon
{
	/// <summary>Every 4s, summons 4 moon spirits that hunt for 5s, dealing 45 damage.</summary>
	public class GhostlightProcessionLantern : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 4;

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 4f, () => Kit.Spirits(p, Kit.Power(p, 4, 0.5f, W5Style.Lunar), 4, 5f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Ectoplasm, 8).AddIngredient(ItemID.ChlorophyteBar, 6).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
