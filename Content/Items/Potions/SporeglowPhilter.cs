using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Global;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Potions
{
	public class SporeglowPhilter : CombatPotion
	{
		protected override int Buff => ModContent.BuffType<SporeglowPhilterBuff>();
		protected override int Minutes => 8;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Deathweed, 1).AddIngredient(ItemID.GlowingMushroom, 3).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>Debuffs you inflict last 30% longer.</summary>
	public class SporeglowPhilterBuff : CombatPotionBuff
	{
		protected override void Apply(Player p, PlayerStatsHandle s, CombatPotionPlayer pp) {
			s.DebuffTime += 0.3f;
		}
	}
}
