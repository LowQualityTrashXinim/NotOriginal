using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Global;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Potions
{
	public class FirstBloodPotion : CombatPotion
	{
		protected override int Buff => ModContent.BuffType<FirstBloodPotionBuff>();
		protected override int Minutes => 6;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Deathweed, 1).AddIngredient(ModContent.ItemType<Rootknot>(), 1).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>Your first hit on each enemy deals 40% more.</summary>
	public class FirstBloodPotionBuff : CombatPotionBuff
	{
		protected override void Apply(Player p, PlayerStatsHandle s, CombatPotionPlayer pp) {
			s.UpdateFullHPDamage += 0.4f;
		}
	}
}
