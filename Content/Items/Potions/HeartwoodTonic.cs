using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Global;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Potions
{
	public class HeartwoodTonic : CombatPotion
	{
		protected override int Buff => ModContent.BuffType<HeartwoodTonicBuff>();
		protected override int Minutes => 8;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Daybloom, 1).AddIngredient(ModContent.ItemType<Heartwood>(), 1).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>+4 defense and +1 life regeneration.</summary>
	public class HeartwoodTonicBuff : CombatPotionBuff
	{
		protected override void Apply(Player p, PlayerStatsHandle s, CombatPotionPlayer pp) {
			p.statDefense += 4;
			p.lifeRegen += 2;
		}
	}
}
