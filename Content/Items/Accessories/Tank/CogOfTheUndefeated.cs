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
	/// <summary>While above 80% life: +10 defense.</summary>
	public class CogOfTheUndefeated : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 4;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 5f);
			Kit.Give(p, Stat.Damage, 0.06f);
			if (Kit.Healthy(p)) Kit.Give(p, Stat.Defense, 10f);
			if (Kit.Hurt(p)) Kit.Give(p, Stat.Resist, 0.1f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.HallowedBar, 8).AddIngredient(ItemID.SpectreBar, 5).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
