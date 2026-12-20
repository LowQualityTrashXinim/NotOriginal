using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Accessories.Combos
{
	public class Shellguard : ComboAccessory
	{
		protected override int[] Parts => new[] { ModContent.ItemType<BeetleCarapace>(), ModContent.ItemType<TurtleShellPendant>() };
		protected override int Rarity => ItemRarityID.Yellow;
		protected override (int item, int stack) Extra => (ItemID.BeetleHusk, 4);
		protected override void Synergy(Player player, ComboPlayer c) { player.statDefense += 6; player.endurance += 0.05f; }
	}
}
