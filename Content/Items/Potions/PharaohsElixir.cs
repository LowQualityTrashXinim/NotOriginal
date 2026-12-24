using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Global;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Potions
{
	public class PharaohsElixir : CombatPotion
	{
		protected override int Buff => ModContent.BuffType<PharaohsElixirBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.Yellow;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Daybloom, 1).AddIngredient(ModContent.ItemType<PharaohsGilt>(), 1).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>+10% damage.</summary>
	public class PharaohsElixirBuff : CombatPotionBuff
	{
		protected override void Apply(Player p, PlayerStatsHandle s, CombatPotionPlayer pp) {
			p.GetDamage(DamageClass.Generic) += 0.10f;
		}
	}
}
