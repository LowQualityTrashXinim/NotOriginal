using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Global;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Potions
{
	public class ConductorsDraught : CombatPotion
	{
		protected override int Buff => ModContent.BuffType<ConductorsDraughtBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.Pink;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Shiverthorn, 1).AddIngredient(ItemID.SoulofLight, 1).AddIngredient(ModContent.ItemType<CogAlloy>(), 1).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>+15% summon damage, +1 minion and +1 sentry.</summary>
	public class ConductorsDraughtBuff : CombatPotionBuff
	{
		protected override void Apply(Player p, PlayerStatsHandle s, CombatPotionPlayer pp) {
			p.GetDamage(DamageClass.Summon) += 0.15f;
			p.maxMinions += 1;
			p.maxTurrets += 1;
		}
	}
}
