using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.HeldItems
{
	/// <summary>Use: fires 30 steel bolts in every direction, dealing 136 damage each.</summary>
	public class GrimoireOfEndlessBlades : HeldTool
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 5;
		protected override int Cooldown => 12;

		protected override bool Use(Player p) {
			return Kit.Ring(p, Kit.Power(p, 5, 0.8f, W5Style.Steel), 30);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 0.8f, () => Kit.Volley(p, Kit.Power(p, 5, 0.6f, W5Style.Steel), 3));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.FragmentStardust, 10).AddIngredient(ItemID.LunarTabletFragment, 8).AddIngredient(ItemID.LunarBar, 10).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
