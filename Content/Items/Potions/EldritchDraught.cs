using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Global;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Potions
{
	public class EldritchDraught : CombatPotion
	{
		protected override int Buff => ModContent.BuffType<EldritchDraughtBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.Red;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Deathweed, 1).AddIngredient(ModContent.ItemType<EldritchSigil>(), 1).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>15% of your damage ignores defense.</summary>
	public class EldritchDraughtBuff : CombatPotionBuff
	{
		protected override void Apply(Player p, PlayerStatsHandle s, CombatPotionPlayer pp) {
			s.TrueDamage_Melee += 0.15f;
			s.TrueDamage_Range += 0.15f;
			s.TrueDamage_Magic += 0.15f;
			s.TrueDamage_Summon += 0.15f;
		}
	}
}
