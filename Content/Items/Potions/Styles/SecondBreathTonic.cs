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
	public class SecondBreathTonic : StylePotion
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 3;
		protected override int Buff => ModContent.BuffType<SecondBreathTonicBuff>();
		protected override int Minutes => 5;

		public override void AddRecipes() {
			CreateRecipe(2).AddIngredient(ItemID.BottledWater, 2).AddIngredient(ItemID.Daybloom).AddIngredient(ItemID.SoulofNight).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>Heals back 25% of the damage you take from hits over 5s.</summary>
	public class SecondBreathTonicBuff : StylePotionBuff
	{
		public override void OnHurt(Player p, Player.HurtInfo info) {
			Kit.Mend(p, info.Damage * 0.25f, 5f);
		}

		public override void ModifyPotion(Player p, ref int heal) {
			heal = (int)(heal * 1.12f);
		}
	}
}
