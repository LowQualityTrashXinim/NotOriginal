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
	/// <summary>Every 10 tiles you move, fires 6 piercing steel bolts at the nearest enemies, dealing 102 damage each.</summary>
	public class WanderingArmoryBelt : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 5;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Speed, 0.1f);
			Kit.Give(p, Stat.Might, 0.1f);
		}

		public override void Late(Player p) {
			if (Kit.Walked(p, this, 0, 10f)) Kit.Volley(p, Kit.Power(p, 5, 0.6f, W5Style.Steel), 6, Flight.Straight);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.FragmentStardust, 10).AddIngredient(ItemID.ChlorophyteBar, 8).AddIngredient(ItemID.LunarBar, 12).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
