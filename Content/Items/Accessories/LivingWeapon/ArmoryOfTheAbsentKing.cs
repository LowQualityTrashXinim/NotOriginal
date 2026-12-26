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
	/// <summary>Every 1.4s, fires 3 piercing steel bolts at the nearest enemies, dealing 54 damage each.</summary>
	public class ArmoryOfTheAbsentKing : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 4;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Might, 0.1f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 1.4f, () => Kit.Volley(p, Kit.Power(p, 4, 0.6f, W5Style.Steel), 3, Flight.Straight));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.HallowedBar, 8).AddIngredient(ItemID.SoulofMight, 5).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
