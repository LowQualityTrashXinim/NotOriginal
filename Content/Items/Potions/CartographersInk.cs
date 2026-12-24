using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Global;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Potions
{
	public class CartographersInk : CombatPotion
	{
		protected override int Buff => ModContent.BuffType<CartographersInkBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.Yellow;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Blinkroot, 1).AddIngredient(ModContent.ItemType<StarchartVellum>(), 1).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>+20% movement speed, +10% attack speed and +6% damage.</summary>
	public class CartographersInkBuff : CombatPotionBuff
	{
		protected override void Apply(Player p, PlayerStatsHandle s, CombatPotionPlayer pp) {
			p.moveSpeed += 0.2f;
			p.GetAttackSpeed(DamageClass.Generic) += 0.1f;
			p.GetDamage(DamageClass.Generic) += 0.06f;
		}
	}
}
