using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Global;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Potions
{
	public class SteadyAimPotion : CombatPotion
	{
		protected override int Buff => ModContent.BuffType<SteadyAimPotionBuff>();
		protected override int Minutes => 6;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Blinkroot, 1).AddIngredient(ItemID.Lens, 1).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>+12% damage on hits that are not critical.</summary>
	public class SteadyAimPotionBuff : CombatPotionBuff
	{
		protected override void Apply(Player p, PlayerStatsHandle s, CombatPotionPlayer pp) {
			s.NonCriticalDamage += 0.12f;
		}
	}
}
