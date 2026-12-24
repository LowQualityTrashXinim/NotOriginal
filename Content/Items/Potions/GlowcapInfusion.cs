using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Global;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Potions
{
	public class GlowcapInfusion : CombatPotion
	{
		protected override int Buff => ModContent.BuffType<GlowcapInfusionBuff>();
		protected override int Minutes => 6;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Moonglow, 1).AddIngredient(ModContent.ItemType<GlowcapFiber>(), 1).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>+10% magic damage and +20 maximum mana.</summary>
	public class GlowcapInfusionBuff : CombatPotionBuff
	{
		protected override void Apply(Player p, PlayerStatsHandle s, CombatPotionPlayer pp) {
			p.GetDamage(DamageClass.Magic) += 0.10f;
			p.statManaMax2 += 20;
		}
	}
}
