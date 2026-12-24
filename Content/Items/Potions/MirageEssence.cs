using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Global;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Potions
{
	public class MirageEssence : CombatPotion
	{
		protected override int Buff => ModContent.BuffType<MirageEssenceBuff>();
		protected override int Minutes => 5;
		protected override int Rarity => ItemRarityID.Green;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Waterleaf, 1).AddIngredient(ModContent.ItemType<MirageSilk>(), 1).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>6% chance to dodge a hit.</summary>
	public class MirageEssenceBuff : CombatPotionBuff
	{
		protected override void Apply(Player p, PlayerStatsHandle s, CombatPotionPlayer pp) {
			s.DodgeChance += 0.06f;
		}
	}
}
