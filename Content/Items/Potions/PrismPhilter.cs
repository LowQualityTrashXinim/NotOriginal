using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Global;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Potions
{
	public class PrismPhilter : CombatPotion
	{
		protected override int Buff => ModContent.BuffType<PrismPhilterBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.LightRed;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Moonglow, 1).AddIngredient(ModContent.ItemType<PrismShard>(), 1).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>+8% critical strike chance.</summary>
	public class PrismPhilterBuff : CombatPotionBuff
	{
		protected override void Apply(Player p, PlayerStatsHandle s, CombatPotionPlayer pp) {
			p.GetCritChance(DamageClass.Generic) += 8f;
		}
	}
}
