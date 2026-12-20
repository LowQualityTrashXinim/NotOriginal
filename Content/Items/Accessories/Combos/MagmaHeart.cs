using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Accessories.Combos
{
	public class MagmaHeart : ComboAccessory
	{
		protected override int[] Parts => new[] { ModContent.ItemType<EmberPouch>(), ModContent.ItemType<ObsidianHeart>() };
		protected override int Rarity => ItemRarityID.Orange;
		protected override (int item, int stack) Extra => (ItemID.HellstoneBar, 5);
		protected override void Synergy(Player player, ComboPlayer c) { player.statDefense += 4; player.buffImmune[BuffID.OnFire] = player.buffImmune[BuffID.Burning] = true; }
	}
}
