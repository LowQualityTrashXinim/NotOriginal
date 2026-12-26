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
	/// <summary>Every 2.4s, drops 2 star beams from the sky on random enemies, dealing 25 damage each.</summary>
	public class FallingStarPin : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 2;

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 2.4f, () => Kit.Skyfall(p, Kit.Power(p, 2, 0.9f, W5Style.Star), 2));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.MeteoriteBar, 8).AddIngredient(ItemID.JungleSpores, 6).AddTile(TileID.Anvils).Register();
		}
	}
}
