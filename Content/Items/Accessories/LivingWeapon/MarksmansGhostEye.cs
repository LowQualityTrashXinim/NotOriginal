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
	/// <summary>Every 1.8s, fires 1 long-range moon bolt at the nearest enemies, dealing 67 damage, more the farther they fly.</summary>
	public class MarksmansGhostEye : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 3;

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 1.8f, () => Kit.Volley(p, Kit.Power(p, 3, 1.3f, W5Style.Lunar), 1, Flight.Sniper));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.SoulofNight, 8).AddIngredient(ItemID.SoulofLight, 6).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
