using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Accessories.Combos
{
	public class HoarfrostBand : ComboAccessory
	{
		protected override int[] Parts => new[] { ModContent.ItemType<FrostCorePendant>(), ModContent.ItemType<PermafrostBand>() };
		protected override int Rarity => ItemRarityID.LightPurple;
		protected override (int item, int stack) Extra => (ItemID.FrostCore, 3);
		protected override void Synergy(Player player, ComboPlayer c) { c.hoarfrostBand = true; player.GetCritChance(DamageClass.Generic) += 5; }
	}
}
