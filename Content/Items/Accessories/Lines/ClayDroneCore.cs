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
	/// <summary>Every 10s, places a sand drone that follows you and fires bolts every 0.75s for 6s, dealing 8 damage.</summary>
	public class ClayDroneCore : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 1;

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 10f, () => Kit.Turret(p, Kit.Power(p, 1, 0.6f, W5Style.Sand), 3, 6f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.SandBlock, 50).AddIngredient(ItemID.GoldBar, 4).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.SandBlock, 50).AddIngredient(ItemID.PlatinumBar, 4).AddTile(TileID.Anvils).Register();
		}
	}
}
