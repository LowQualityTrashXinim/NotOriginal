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
	/// <summary>Every 5s, summons 3 bone spirits that hunt for 4s, dealing 31 damage.</summary>
	public class DancingSkull : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 3;

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 5f, () => Kit.Spirits(p, Kit.Power(p, 3, 0.6f, W5Style.Bone), 3, 4f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.SoulofNight, 8).AddIngredient(ItemID.SoulofFlight, 6).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
