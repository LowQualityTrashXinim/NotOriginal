using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Accessories.Combos
{
	public class ResonantPeg : ComboAccessory
	{
		protected override int[] Parts => new[] { ModContent.ItemType<EchoCharm>(), ModContent.ItemType<TuningPeg>() };
		protected override int Rarity => ItemRarityID.LightPurple;
		protected override (int item, int stack) Extra => (ItemID.HallowedBar, 15);
		protected override void Synergy(Player player, ComboPlayer c) { c.resonantPeg = true; player.GetDamage(DamageClass.Generic) += 0.08f; }
	}
}
