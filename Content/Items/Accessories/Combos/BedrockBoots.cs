using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Accessories.Combos
{
	public class BedrockBoots : ComboAccessory
	{
		protected override int[] Parts => new[] { ModContent.ItemType<QuakeBoots>(), ModContent.ItemType<SandbagBelt>() };
		protected override int Rarity => ItemRarityID.Green;
		protected override (int item, int stack) Extra => (ItemID.Obsidian, 20);
		protected override void Synergy(Player player, ComboPlayer c) { c.bedrockBoots = true; player.statDefense += 6; player.moveSpeed += 0.1f; }
	}
}
