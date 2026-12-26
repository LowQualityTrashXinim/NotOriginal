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
	public class KnifeThrowersSchnapps : StylePotion
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 3;
		protected override int Buff => ModContent.BuffType<KnifeThrowersSchnappsBuff>();
		protected override int Minutes => 6;

		public override void AddRecipes() {
			CreateRecipe(2).AddIngredient(ItemID.BottledWater, 2).AddIngredient(ItemID.Waterleaf).AddIngredient(ItemID.SoulofNight).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>Every 1s, fires 2 piercing steel bolts at the nearest enemies, dealing 28 damage each.</summary>
	public class KnifeThrowersSchnappsBuff : StylePotionBuff
	{
		public override void Late(Player p) {
			Kit.Every(p, this, 0, 1f, () => Kit.Volley(p, Kit.Power(p, 3, 0.55f, W5Style.Steel), 2, Flight.Straight));
		}
	}
}
