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
		protected override (int item, int stack) Extra => (ItemID.LunarBar, 5);
		protected override void Synergy(Player player, ComboPlayer c) { player.statDefense += 6; player.endurance += 0.05f; }
	}
}
