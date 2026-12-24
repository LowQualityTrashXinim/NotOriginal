using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Global;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Potions
{
	public class StarlitDraught : CombatPotion
	{
		protected override int Buff => ModContent.BuffType<StarlitDraughtBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.Yellow;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Moonglow, 1).AddIngredient(ModContent.ItemType<StarlitPlume>(), 1).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>+10% critical strike chance and +20% critical strike damage.</summary>
	public class StarlitDraughtBuff : CombatPotionBuff
	{
		protected override void Apply(Player p, PlayerStatsHandle s, CombatPotionPlayer pp) {
			p.GetCritChance(DamageClass.Generic) += 10f;
			s.UpdateCritDamage += 0.2f;
		}
	}
}
