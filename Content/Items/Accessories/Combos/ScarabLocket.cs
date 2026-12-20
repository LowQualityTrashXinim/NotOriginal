using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Accessories.Combos
{
	public class ScarabLocket : ComboAccessory
	{
		protected override int[] Parts => new[] { ModContent.ItemType<CrystalHeartLocket>(), ModContent.ItemType<ScarabBrooch>() };
		protected override int Rarity => ItemRarityID.Yellow;
		protected override (int item, int stack) Extra => (ItemID.CrystalShard, 30);
		protected override void Synergy(Player player, ComboPlayer c) { c.scarabLocket = true; player.statDefense += 8; }
	}
}
