using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Accessories.Combos
{
	public class ClockworkGauntlet : ComboAccessory
	{
		protected override int[] Parts => new[] { ModContent.ItemType<GearworkGauntlet>(), ModContent.ItemType<Gearbox>() };
		protected override int Rarity => ItemRarityID.LightPurple;
		protected override (int item, int stack) Extra => (ItemID.HallowedBar, 15);
		protected override void Synergy(Player player, ComboPlayer c) { c.clockworkGauntlet = true; player.GetAttackSpeed(DamageClass.Generic) += 0.08f; }
	}
}
