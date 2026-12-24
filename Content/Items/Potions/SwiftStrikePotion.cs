using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Global;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Potions
{
	public class SwiftStrikePotion : CombatPotion
	{
		protected override int Buff => ModContent.BuffType<SwiftStrikePotionBuff>();
		protected override int Minutes => 6;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Blinkroot, 1).AddIngredient(ItemID.Feather, 2).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>+8% attack speed.</summary>
	public class SwiftStrikePotionBuff : CombatPotionBuff
	{
		protected override void Apply(Player p, PlayerStatsHandle s, CombatPotionPlayer pp) {
			p.GetAttackSpeed(DamageClass.Generic) += 0.08f;
		}
	}
}
