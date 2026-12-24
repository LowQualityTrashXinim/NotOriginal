using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Global;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Potions
{
	public class ClockworkOil : CombatPotion
	{
		protected override int Buff => ModContent.BuffType<ClockworkOilBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.Pink;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Blinkroot, 1).AddIngredient(ModContent.ItemType<CogAlloy>(), 1).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>+12% attack speed.</summary>
	public class ClockworkOilBuff : CombatPotionBuff
	{
		protected override void Apply(Player p, PlayerStatsHandle s, CombatPotionPlayer pp) {
			p.GetAttackSpeed(DamageClass.Generic) += 0.12f;
		}
	}
}
