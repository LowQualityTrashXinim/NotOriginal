using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Accessories.Combos
{
	public class SunbloomCorsage : ComboAccessory
	{
		protected override int[] Parts => new[] { ModContent.ItemType<ThornyCorsage>(), ModContent.ItemType<SunleafBloom>() };
		protected override int Rarity => ItemRarityID.Yellow;
		protected override (int item, int stack) Extra => (ItemID.LifeFruit, 5);
		protected override void Synergy(Player player, ComboPlayer c) { c.sunbloomCorsage = true; player.statLifeMax2 += 30; }
	}
}
