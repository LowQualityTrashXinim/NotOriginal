using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Global;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Potions
{
	public class BurrowersElixir : CombatPotion
	{
		protected override int Buff => ModContent.BuffType<BurrowersElixirBuff>();
		protected override int Minutes => 6;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Deathweed, 1).AddIngredient(ModContent.ItemType<BurrowTuft>(), 1).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>+15% critical strike damage.</summary>
	public class BurrowersElixirBuff : CombatPotionBuff
	{
		protected override void Apply(Player p, PlayerStatsHandle s, CombatPotionPlayer pp) {
			s.UpdateCritDamage += 0.15f;
		}
	}
}
