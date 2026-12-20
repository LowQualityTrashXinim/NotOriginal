using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Accessories.Combos
{
	public class Collapsar : ComboAccessory
	{
		protected override int[] Parts => new[] { ModContent.ItemType<EventHorizon>(), ModContent.ItemType<DeferredHourglass>() };
		protected override int Rarity => ItemRarityID.Red;
		protected override (int item, int stack) Extra => (ItemID.LunarBar, 15);
		protected override void Synergy(Player player, ComboPlayer c) { c.collapsar = true; player.statDefense += 10; player.endurance += 0.08f; }
	}
}
