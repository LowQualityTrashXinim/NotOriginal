using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Accessories.Combos
{
	public class BrambleMantle : ComboAccessory
	{
		protected override int[] Parts => new[] { ModContent.ItemType<CactusShell>(), ModContent.ItemType<BriarMantle>() };
		protected override int Rarity => ItemRarityID.Orange;
		protected override (int item, int stack) Extra => (ItemID.Stinger, 15);
		protected override void Synergy(Player player, ComboPlayer c) { c.brambleMantle = true; player.statDefense += 6; }
	}
}
