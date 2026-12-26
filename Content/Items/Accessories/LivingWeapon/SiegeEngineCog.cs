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
	/// <summary>Every 8s, places a lightning rod that calls down lightning every 0.75s for 6s, dealing 72 damage.</summary>
	public class SiegeEngineCog : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 4;

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 8f, () => Kit.Turret(p, Kit.Power(p, 4, 0.8f, W5Style.Electric), 1, 6f));
			Kit.Every(p, this, 1, 2.4f, () => Kit.Volley(p, Kit.Power(p, 4, 1f, W5Style.Brass), 1, Flight.Sticky));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.SoulofMight, 6).AddIngredient(ItemID.HallowedBar, 6).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
