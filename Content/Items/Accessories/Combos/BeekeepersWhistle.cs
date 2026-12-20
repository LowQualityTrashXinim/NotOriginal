using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Accessories.Combos
{
	public class BeekeepersWhistle : ComboAccessory
	{
		protected override int[] Parts => new[] { ModContent.ItemType<HuntersWhistle>(), ModContent.ItemType<PollinatorsWreath>() };
		protected override int Rarity => ItemRarityID.Yellow;
		protected override (int item, int stack) Extra => (ItemID.BeeWax, 25);
		protected override void Synergy(Player player, ComboPlayer c) { c.beekeepersWhistle = true; player.maxMinions += 1; }
	}
}
