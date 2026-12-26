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
	public class RunnersNitro : StylePotion
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 2;
		protected override int Buff => ModContent.BuffType<RunnersNitroBuff>();
		protected override int Minutes => 6;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Shiverthorn).AddIngredient(ItemID.SharkFin).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>Every 12 tiles you move, fires 2 piercing steel bolts at the nearest enemies, dealing 19 damage each.</summary>
	public class RunnersNitroBuff : StylePotionBuff
	{
		protected override void Apply(Player p) {
			Kit.Give(p, Stat.Speed, 0.08f);
		}

		public override void Late(Player p) {
			if (Kit.Walked(p, this, 0, 12f)) Kit.Volley(p, Kit.Power(p, 2, 0.7f, W5Style.Steel), 2, Flight.Straight);
		}
	}
}
