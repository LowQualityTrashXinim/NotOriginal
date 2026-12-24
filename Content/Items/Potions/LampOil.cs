using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Global;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Potions
{
	public class LampOil : CombatPotion
	{
		protected override int Buff => ModContent.BuffType<LampOilBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.Green;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Shiverthorn, 1).AddIngredient(ModContent.ItemType<WispWax>(), 1).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>+10% summon damage and +1 minion.</summary>
	public class LampOilBuff : CombatPotionBuff
	{
		protected override void Apply(Player p, PlayerStatsHandle s, CombatPotionPlayer pp) {
			p.GetDamage(DamageClass.Summon) += 0.10f;
			p.maxMinions += 1;
		}
	}
}
