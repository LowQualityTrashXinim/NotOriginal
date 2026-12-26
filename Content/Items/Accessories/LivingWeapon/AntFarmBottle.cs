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
	/// <summary>Every 5s, summons 1 sand spirit that hunts for 4s, dealing 7 damage.</summary>
	public class AntFarmBottle : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 1;

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 5f, () => Kit.Spirits(p, Kit.Power(p, 1, 0.5f, W5Style.Sand), 1, 4f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.SandBlock, 50).AddIngredient(ItemID.FallenStar, 3).AddTile(TileID.Anvils).Register();
		}
	}
}
