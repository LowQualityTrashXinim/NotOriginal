using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Global;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Potions
{
	public class SirensDraught : CombatPotion
	{
		protected override int Buff => ModContent.BuffType<SirensDraughtBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.LightRed;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Waterleaf, 1).AddIngredient(ModContent.ItemType<SirenScale>(), 1).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>+12% magic damage and 15% less mana cost.</summary>
	public class SirensDraughtBuff : CombatPotionBuff
	{
		protected override void Apply(Player p, PlayerStatsHandle s, CombatPotionPlayer pp) {
			p.GetDamage(DamageClass.Magic) += 0.12f;
			p.manaCost -= 0.15f;
		}
	}
}
