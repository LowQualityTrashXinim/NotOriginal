using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Global;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Potions
{
	public class EmberBronzeElixir : CombatPotion
	{
		protected override int Buff => ModContent.BuffType<EmberBronzeElixirBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.Orange;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Fireblossom, 1).AddIngredient(ModContent.ItemType<EmberBronze>(), 1).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>+6% damage and 4 armor penetration.</summary>
	public class EmberBronzeElixirBuff : CombatPotionBuff
	{
		protected override void Apply(Player p, PlayerStatsHandle s, CombatPotionPlayer pp) {
			p.GetDamage(DamageClass.Generic) += 0.06f;
			p.GetArmorPenetration(DamageClass.Generic) += 4;
		}
	}
}
