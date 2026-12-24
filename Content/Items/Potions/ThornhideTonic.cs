using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Global;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Potions
{
	public class ThornhideTonic : CombatPotion
	{
		protected override int Buff => ModContent.BuffType<ThornhideTonicBuff>();
		protected override int Minutes => 8;
		protected override int Rarity => ItemRarityID.Green;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Daybloom, 1).AddIngredient(ModContent.ItemType<Thornhide>(), 1).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>Enemies that touch you take 40% of the damage back.</summary>
	public class ThornhideTonicBuff : CombatPotionBuff
	{
		protected override void Apply(Player p, PlayerStatsHandle s, CombatPotionPlayer pp) {
			s.UpdateThorn += 0.4f;
		}
	}
}
