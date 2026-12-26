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
	/// <summary>Every 3s, drops 1 lightning beam from the sky on random enemies, dealing 16 damage.</summary>
	public class RainStick : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 1;

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 3f, () => Kit.Skyfall(p, Kit.Power(p, 1, 1.2f, W5Style.Electric), 1));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Topaz, 6).AddIngredient(ItemID.FallenStar, 3).AddTile(TileID.Anvils).Register();
		}
	}
}
