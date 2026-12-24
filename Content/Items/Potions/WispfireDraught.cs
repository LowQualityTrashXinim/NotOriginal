using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Global;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Potions
{
	public class WispfireDraught : CombatPotion
	{
		protected override int Buff => ModContent.BuffType<WispfireDraughtBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.Green;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Fireblossom, 1).AddIngredient(ModContent.ItemType<WispCinder>(), 1).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>Your hits set enemies on fire.</summary>
	public class WispfireDraughtBuff : CombatPotionBuff
	{
		protected override void Apply(Player p, PlayerStatsHandle s, CombatPotionPlayer pp) {
			pp.onHit.Add((BuffID.OnFire, 180));
		}
	}
}
