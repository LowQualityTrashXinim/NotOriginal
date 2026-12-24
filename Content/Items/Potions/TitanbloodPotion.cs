using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Global;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Potions
{
	public class TitanbloodPotion : CombatPotion
	{
		protected override int Buff => ModContent.BuffType<TitanbloodPotionBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.Pink;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Shiverthorn, 1).AddIngredient(ItemID.SoulofMight, 1).AddIngredient(ModContent.ItemType<ValorShard>(), 1).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>+60 barrier, each point blocks 15% more damage.</summary>
	public class TitanbloodPotionBuff : CombatPotionBuff
	{
		protected override void Apply(Player p, PlayerStatsHandle s, CombatPotionPlayer pp) {
			AegisPlayer a = p.GetModPlayer<AegisPlayer>();
			a.barrierMax += 60f;
			a.barrierBlock *= 1.15f;
		}
	}
}
