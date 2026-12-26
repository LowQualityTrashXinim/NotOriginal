using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.Potions.Styles
{
	public class BottledTempest : StylePotion
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 3;
		protected override int Buff => ModContent.BuffType<BottledTempestBuff>();
		protected override int Minutes => 6;

		public override void AddRecipes() {
			CreateRecipe(2).AddIngredient(ItemID.BottledWater, 2).AddIngredient(ItemID.Blinkroot).AddIngredient(ItemID.SoulofFlight).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>Every 4s, sends a water tornado at the nearest enemy that drags enemies along, dealing 28 damage 4 times per second for 3s.</summary>
	public class BottledTempestBuff : StylePotionBuff
	{
		protected override void Apply(Player p) {
			Kit.Give(p, Stat.Tempo, 0.08f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 4f, () => Kit.Twister(p, Kit.Power(p, 3, 0.55f, W5Style.Water)));
		}
	}
}
