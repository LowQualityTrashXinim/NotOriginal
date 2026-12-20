using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Accessories.Combos
{
	public class StarfirePlume : ComboAccessory
	{
		protected override int[] Parts => new[] { ModContent.ItemType<CometTail>(), ModContent.ItemType<PhoenixPlume>() };
		protected override int Rarity => ItemRarityID.Yellow;
		protected override (int item, int stack) Extra => (ItemID.SoulofFlight, 10);
		protected override void Synergy(Player player, ComboPlayer c) { player.moveSpeed += 0.08f; }
	}
}
