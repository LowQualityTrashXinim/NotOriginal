using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Global;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Potions
{
	public class SnipersTonic : CombatPotion
	{
		protected override int Buff => ModContent.BuffType<SnipersTonicBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.Pink;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Blinkroot, 1).AddIngredient(ItemID.SoulofSight, 1).AddIngredient(ModContent.ItemType<PrismMote>(), 1).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>+15% ranged damage and +10% critical strike damage.</summary>
	public class SnipersTonicBuff : CombatPotionBuff
	{
		protected override void Apply(Player p, PlayerStatsHandle s, CombatPotionPlayer pp) {
			p.GetDamage(DamageClass.Ranged) += 0.15f;
			s.UpdateCritDamage += 0.1f;
		}
	}
}
