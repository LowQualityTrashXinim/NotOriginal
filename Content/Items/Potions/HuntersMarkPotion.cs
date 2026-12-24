using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Global;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Potions
{
	public class HuntersMarkPotion : CombatPotion
	{
		protected override int Buff => ModContent.BuffType<HuntersMarkPotionBuff>();
		protected override int Minutes => 6;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Blinkroot, 1).AddIngredient(ItemID.Lens, 2).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>+5% critical strike chance and +10% critical strike damage.</summary>
	public class HuntersMarkPotionBuff : CombatPotionBuff
	{
		protected override void Apply(Player p, PlayerStatsHandle s, CombatPotionPlayer pp) {
			p.GetCritChance(DamageClass.Generic) += 5f;
			s.UpdateCritDamage += 0.1f;
		}
	}
}
