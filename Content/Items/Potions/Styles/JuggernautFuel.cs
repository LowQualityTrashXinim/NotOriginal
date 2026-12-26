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
	public class JuggernautFuel : StylePotion
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 4;
		protected override int Buff => ModContent.BuffType<JuggernautFuelBuff>();
		protected override int Minutes => 6;

		public override void AddRecipes() {
			CreateRecipe(2).AddIngredient(ItemID.BottledWater, 2).AddIngredient(ItemID.Fireblossom).AddIngredient(ItemID.ChlorophyteOre, 3).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>While moving fast: +8 defense.</summary>
	public class JuggernautFuelBuff : StylePotionBuff
	{
		protected override void Apply(Player p) {
			if (Kit.Moving(p)) Kit.Give(p, Stat.Defense, 8f);
		}

		public override void Late(Player p) {
			if (Kit.Walked(p, this, 0, 20f)) Kit.Nova(p, Kit.Thorn(p, 4, 0.9f, W5Style.Steel), 9f);
		}
	}
}
