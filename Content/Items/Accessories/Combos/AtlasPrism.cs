using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Accessories.Combos
{
	public class AtlasPrism : ComboAccessory
	{
		protected override int[] Parts => new[] { ModContent.ItemType<AtlasFragment>(), ModContent.ItemType<FragmentPrism>() };
		protected override int Rarity => ItemRarityID.Red;
		protected override (int item, int stack) Extra => (ItemID.LunarBar, 15);
		protected override void Synergy(Player player, ComboPlayer c) { player.maxMinions += 2; }
	}
}
