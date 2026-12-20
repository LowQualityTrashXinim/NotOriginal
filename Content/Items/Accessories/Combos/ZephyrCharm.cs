using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Accessories.Combos
{
	public class ZephyrCharm : ComboAccessory
	{
		protected override int[] Parts => new[] { ModContent.ItemType<FeatherAnklet>(), ModContent.ItemType<PixieCharm>() };
		protected override int Rarity => ItemRarityID.Pink;
		protected override (int item, int stack) Extra => (ItemID.PixieDust, 30);
		protected override void Synergy(Player player, ComboPlayer c) { c.zephyrCharm = true; player.moveSpeed += 0.15f; player.jumpSpeedBoost += 2f; }
	}
}
