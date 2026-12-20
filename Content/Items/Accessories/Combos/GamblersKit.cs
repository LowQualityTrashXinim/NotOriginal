using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Accessories.Combos
{
	public class GamblersKit : ComboAccessory
	{
		protected override int[] Parts => new[] { ModContent.ItemType<LuckyPebble>(), ModContent.ItemType<BoneDice>() };
		protected override int Rarity => ItemRarityID.Green;
		protected override (int item, int stack) Extra => (ItemID.FallenStar, 15);
		protected override void Synergy(Player player, ComboPlayer c) { c.gamblersKit = true; player.GetCritChance(DamageClass.Generic) += 10; }
	}
}
