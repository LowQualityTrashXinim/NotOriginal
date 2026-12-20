using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Accessories.Combos
{
	public class TwilightAmulet : ComboAccessory
	{
		protected override int[] Parts => new[] { ModContent.ItemType<SunDiskAmulet>(), ModContent.ItemType<PenumbralShroud>() };
		protected override int Rarity => ItemRarityID.Cyan;
		protected override (int item, int stack) Extra => (ItemID.LunarTabletFragment, 15);
		protected override void Synergy(Player player, ComboPlayer c) { c.twilightAmulet = true; player.GetDamage(DamageClass.Generic) += 0.06f; }
	}
}
