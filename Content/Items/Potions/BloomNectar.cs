using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Global;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Potions
{
	public class BloomNectar : CombatPotion
	{
		protected override int Buff => ModContent.BuffType<BloomNectarBuff>();
		protected override int Minutes => 8;
		protected override int Rarity => ItemRarityID.Lime;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Daybloom, 1).AddIngredient(ModContent.ItemType<BloomCore>(), 1).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>+3 life regeneration.</summary>
	public class BloomNectarBuff : CombatPotionBuff
	{
		protected override void Apply(Player p, PlayerStatsHandle s, CombatPotionPlayer pp) {
			p.lifeRegen += 6;
			AegisPlayer a = p.GetModPlayer<AegisPlayer>();
			a.overhealCap = System.Math.Max(a.overhealCap, 40);
		}
	}
}
