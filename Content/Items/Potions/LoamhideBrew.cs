using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Global;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Potions
{
	public class LoamhideBrew : CombatPotion
	{
		protected override int Buff => ModContent.BuffType<LoamhideBrewBuff>();
		protected override int Minutes => 6;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Moonglow, 1).AddIngredient(ModContent.ItemType<Loamhide>(), 1).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>6% less damage taken.</summary>
	public class LoamhideBrewBuff : CombatPotionBuff
	{
		protected override void Apply(Player p, PlayerStatsHandle s, CombatPotionPlayer pp) {
			p.endurance += 0.06f;
		}
	}
}
