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
	/// <summary>Killing an enemy gives you +15% Might for 6s.</summary>
	public class HarvestMoonHorn : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 3;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Might, 0.08f);
		}

		public override void OnSlay(Player p, NPC target) {
			Kit.Boost(p, Stat.Might, 0.15f, 6f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.SoulofNight, 8).AddIngredient(ItemID.MythrilBar, 6).AddTile(TileID.MythrilAnvil).Register();
			CreateRecipe().AddIngredient(ItemID.SoulofNight, 8).AddIngredient(ItemID.OrichalcumBar, 6).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
