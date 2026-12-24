using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Global;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Potions
{
	public class GodsparkElixir : CombatPotion
	{
		protected override int Buff => ModContent.BuffType<GodsparkElixirBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.Red;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Daybloom, 1).AddIngredient(ItemID.LunarBar, 1).AddIngredient(ModContent.ItemType<Godspark>(), 1).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>+15% damage and +10 defense.</summary>
	public class GodsparkElixirBuff : CombatPotionBuff
	{
		protected override void Apply(Player p, PlayerStatsHandle s, CombatPotionPlayer pp) {
			p.GetDamage(DamageClass.Generic) += 0.15f;
			p.statDefense += 10;
		}
	}
}
