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
	/// <summary>Every 0.9s, sends a lightning beam through up to 8 enemies, dealing 68 damage each, inflicting 1 Shock.</summary>
	public class StormcallersDrum : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 5;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Tempo, 0.1f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 0.9f, () => Kit.Chain(p, Kit.Power(p, 5, 0.4f, W5Style.Electric, Affliction.Shock, 1), 8));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.FragmentVortex, 10).AddIngredient(ItemID.LunarTabletFragment, 8).AddIngredient(ItemID.LunarBar, 12).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
