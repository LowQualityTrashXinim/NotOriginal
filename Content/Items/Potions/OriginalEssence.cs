using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Global;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Potions
{
	public class OriginalEssence : CombatPotion
	{
		protected override int Buff => ModContent.BuffType<OriginalEssenceBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.Red;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Daybloom, 1).AddIngredient(ModContent.ItemType<OriginFragment>(), 1).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>Hits heal 2% of the damage dealt (at most once per second).</summary>
	public class OriginalEssenceBuff : CombatPotionBuff
	{
		protected override void Apply(Player p, PlayerStatsHandle s, CombatPotionPlayer pp) {
			s.LifeSteal += 0.02f;
			s.LifeSteal.Flat += 0.01f;
			AegisPlayer a = p.GetModPlayer<AegisPlayer>();
			a.overhealCap = System.Math.Max(a.overhealCap, 80);
		}
	}
}
