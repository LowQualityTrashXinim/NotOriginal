using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Global;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Potions
{
	public class VenomSpitPotion : CombatPotion
	{
		protected override int Buff => ModContent.BuffType<VenomSpitPotionBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.Pink;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Deathweed, 1).AddIngredient(ItemID.SpiderFang, 2).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>Your hits inflict Venom.</summary>
	public class VenomSpitPotionBuff : CombatPotionBuff
	{
		protected override void Apply(Player p, PlayerStatsHandle s, CombatPotionPlayer pp) {
			pp.onHit.Add((BuffID.Venom, 180));
		}
	}
}
