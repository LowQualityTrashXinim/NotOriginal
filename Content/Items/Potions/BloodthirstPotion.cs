using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Global;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Potions
{
	public class BloodthirstPotion : CombatPotion
	{
		protected override int Buff => ModContent.BuffType<BloodthirstPotionBuff>();
		protected override int Minutes => 5;
		protected override int Rarity => ItemRarityID.Green;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Deathweed, 1).AddIngredient(ItemID.Stinger, 2).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>Hits heal 1% of the damage dealt (at most once per second).</summary>
	public class BloodthirstPotionBuff : CombatPotionBuff
	{
		protected override void Apply(Player p, PlayerStatsHandle s, CombatPotionPlayer pp) {
			s.LifeSteal += 0.01f;
			s.LifeSteal.Flat += 0.01f;
		}
	}
}
