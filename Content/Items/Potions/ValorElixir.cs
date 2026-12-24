using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Global;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Potions
{
	public class ValorElixir : CombatPotion
	{
		protected override int Buff => ModContent.BuffType<ValorElixirBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.LightRed;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Daybloom, 1).AddIngredient(ModContent.ItemType<ValorShard>(), 1).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>+8 defense and +8% melee damage.</summary>
	public class ValorElixirBuff : CombatPotionBuff
	{
		protected override void Apply(Player p, PlayerStatsHandle s, CombatPotionPlayer pp) {
			p.statDefense += 8;
			p.GetDamage(DamageClass.Melee) += 0.08f;
		}
	}
}
