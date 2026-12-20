using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Accessories.Combos
{
	public class SpectralRefractor : ComboAccessory
	{
		protected override int[] Parts => new[] { ModContent.ItemType<RefractingLens>(), ModContent.ItemType<SpectrumLens>() };
		protected override int Rarity => ItemRarityID.Pink;
		protected override (int item, int stack) Extra => (ItemID.SoulofSight, 15);
		protected override void Synergy(Player player, ComboPlayer c) { c.spectralRefractor = true; player.GetCritChance(DamageClass.Ranged) += 8; player.GetCritChance(DamageClass.Magic) += 8; }
	}
}
