using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.Accessories.Tank
{
	/// <summary>Heals back 35% of the damage you take from hits over 5s.</summary>
	public class MantleOfAThousandScars : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 5;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 6f);
			Kit.Give(p, Stat.Resist, 0.015f * Kit.Missing(p));
			Kit.Give(p, Stat.Thorns, 0.08f * Kit.Missing(p));
		}

		public override void OnHurt(Player p, Player.HurtInfo info) {
			Kit.Mend(p, info.Damage * 0.35f, 5f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.FragmentStardust, 10).AddIngredient(ItemID.SoulofFright, 6).AddIngredient(ItemID.LunarBar, 5).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
