using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Global;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Potions
{
	public class OverflowPotion : CombatPotion
	{
		protected override int Buff => ModContent.BuffType<OverflowPotionBuff>();
		protected override int Minutes => 8;
		protected override int Rarity => ItemRarityID.Green;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Daybloom, 1).AddIngredient(ItemID.Waterleaf, 1).AddIngredient(ModContent.ItemType<Heartwood>(), 1).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>Healing past full life becomes overheal, up to 30.</summary>
	public class OverflowPotionBuff : CombatPotionBuff
	{
		protected override void Apply(Player p, PlayerStatsHandle s, CombatPotionPlayer pp) {
			AegisPlayer a = p.GetModPlayer<AegisPlayer>();
			a.overhealCap = System.Math.Max(a.overhealCap, 30);
		}
	}
}
