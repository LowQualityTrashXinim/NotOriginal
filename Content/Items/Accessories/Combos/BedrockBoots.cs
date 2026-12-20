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
		protected override (int item, int stack) Extra => (ItemID.StoneBlock, 50);
		protected override void Synergy(Player player, ComboPlayer c) { player.statDefense += 4; player.moveSpeed += 0.05f; }
	}
}
