using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Global;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Potions
{
	public class RimeDraught : CombatPotion
	{
		protected override int Buff => ModContent.BuffType<RimeDraughtBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.Pink;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Shiverthorn, 1).AddIngredient(ModContent.ItemType<RimeShard>(), 1).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>Your hits inflict Frostbite.</summary>
	public class RimeDraughtBuff : CombatPotionBuff
	{
		protected override void Apply(Player p, PlayerStatsHandle s, CombatPotionPlayer pp) {
			pp.onHit.Add((BuffID.Frostburn2, 180));
		}
	}
}
