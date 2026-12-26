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
	/// <summary>Every 1s, fires 4 homing steel bolts at the nearest enemies, dealing 85 damage each.</summary>
	public class BookOfLivingBlades : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 5;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Might, 0.15f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 1f, () => Kit.Volley(p, Kit.Power(p, 5, 0.5f, W5Style.Steel), 4));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.FragmentStardust, 10).AddIngredient(ItemID.SoulofMight, 6).AddIngredient(ItemID.LunarBar, 6).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
