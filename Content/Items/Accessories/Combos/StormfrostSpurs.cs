using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Accessories.Combos
{
	public class StormfrostSpurs : ComboAccessory
	{
		protected override int[] Parts => new[] { ModContent.ItemType<FrostbiteSpurs>(), ModContent.ItemType<StaticCoil>() };
		protected override int Rarity => ItemRarityID.Pink;
		protected override (int item, int stack) Extra => (ItemID.FrostCore, 3);
		protected override void Synergy(Player player, ComboPlayer c) { c.stormfrostSpurs = true; player.moveSpeed += 0.12f; }
	}
}
