using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Global;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Potions
{
	public class RootbarkDraught : CombatPotion
	{
		protected override int Buff => ModContent.BuffType<RootbarkDraughtBuff>();
		protected override int Minutes => 6;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Blinkroot, 1).AddIngredient(ModContent.ItemType<Rootknot>(), 1).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>+8% melee damage and +5% melee speed.</summary>
	public class RootbarkDraughtBuff : CombatPotionBuff
	{
		protected override void Apply(Player p, PlayerStatsHandle s, CombatPotionPlayer pp) {
			p.GetDamage(DamageClass.Melee) += 0.08f;
			p.GetAttackSpeed(DamageClass.Melee) += 0.05f;
		}
	}
}
