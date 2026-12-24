using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Global;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Potions
{
	public class ArchiveInk : CombatPotion
	{
		protected override int Buff => ModContent.BuffType<ArchiveInkBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.Pink;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Deathweed, 1).AddIngredient(ModContent.ItemType<ArchiveFragment>(), 1).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>Hits deal 8% of your weapon damage extra, more for each debuff on the enemy.</summary>
	public class ArchiveInkBuff : CombatPotionBuff
	{
		protected override void Apply(Player p, PlayerStatsHandle s, CombatPotionPlayer pp) {
			s.DebuffDamage += 0.08f;
			s.DebuffTime += 0.2f;
		}
	}
}
