using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Global;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Potions
{
	public class ExecutionersDraught : CombatPotion
	{
		protected override int Buff => ModContent.BuffType<ExecutionersDraughtBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.Pink;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Deathweed, 1).AddIngredient(ItemID.SoulofFright, 1).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>+20% damage to enemies below 30% life.</summary>
	public class ExecutionersDraughtBuff : CombatPotionBuff
	{
		protected override void Apply(Player p, PlayerStatsHandle s, CombatPotionPlayer pp) {
			pp.lowLifeBonus += 0.2f;
		}
	}
}
