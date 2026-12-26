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
	public class MilkOfTheWorldTurtle : StylePotion
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 5;
		protected override int Buff => ModContent.BuffType<MilkOfTheWorldTurtleBuff>();
		protected override int Minutes => 8;

		public override void AddRecipes() {
			CreateRecipe(4).AddIngredient(ItemID.BottledWater, 4).AddIngredient(ItemID.Moonglow).AddIngredient(ItemID.FragmentNebula).AddIngredient(ItemID.Deathweed).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>+60 max life.</summary>
	public class MilkOfTheWorldTurtleBuff : StylePotionBuff
	{
		protected override void Apply(Player p) {
			Kit.Give(p, Stat.Life, 60f);
			Kit.Give(p, Stat.Regen, 2f);
			Kit.Give(p, Stat.Thorns, 0.04f * (Kit.Style(p).life / 100));
		}
	}
}
