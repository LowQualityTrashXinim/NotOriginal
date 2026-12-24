using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Global;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Potions
{
	public class PhantomDraught : CombatPotion
	{
		protected override int Buff => ModContent.BuffType<PhantomDraughtBuff>();
		protected override int Minutes => 5;
		protected override int Rarity => ItemRarityID.Pink;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Moonglow, 1).AddIngredient(ItemID.SoulofNight, 1).AddIngredient(ModContent.ItemType<MirrorEssence>(), 1).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>10% chance to dodge a hit.</summary>
	public class PhantomDraughtBuff : CombatPotionBuff
	{
		protected override void Apply(Player p, PlayerStatsHandle s, CombatPotionPlayer pp) {
			s.DodgeChance += 0.10f;
		}
	}
}
