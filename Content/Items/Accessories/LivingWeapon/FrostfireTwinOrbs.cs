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
	/// <summary>3 fire orbs circle you at 8 tiles, dealing 54 damage, inflicting 1 Burn.</summary>
	public class FrostfireTwinOrbs : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 4;

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 3f, () => Kit.Orbit(p, Kit.Power(p, 4, 0.6f, W5Style.Fire, Affliction.Burn, 1), 3, 8f));
			Kit.Every(p, this, 1, 3f, () => Kit.Orbit(p, Kit.Power(p, 4, 0.8f, W5Style.Ice, Affliction.Frost, 1), 2, 13f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.SoulofFright, 6).AddIngredient(ItemID.ChlorophyteBar, 6).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
