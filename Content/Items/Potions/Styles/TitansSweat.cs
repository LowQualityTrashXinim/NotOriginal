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
	public class TitansSweat : StylePotion
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 4;
		protected override int Buff => ModContent.BuffType<TitansSweatBuff>();
		protected override int Minutes => 6;

		public override void AddRecipes() {
			CreateRecipe(2).AddIngredient(ItemID.BottledWater, 2).AddIngredient(ItemID.Blinkroot).AddIngredient(ItemID.Ectoplasm).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>A single hit can't take more than 45% of your max life.</summary>
	public class TitansSweatBuff : StylePotionBuff
	{
		protected override void Apply(Player p) {
			Kit.Give(p, Stat.Defense, 8f);
			Kit.Give(p, Stat.Speed, -0.05f);
		}

		public override void ModifyHurt(Player p, ref Player.HurtModifiers m) {
			m.ModifyHurtInfo += (ref Player.HurtInfo h) => h.Damage = Math.Min(h.Damage, (int)(p.statLifeMax2 * 0.45f));
		}
	}
}
