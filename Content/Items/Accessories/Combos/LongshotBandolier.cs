using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Accessories.Combos
{
	public class LongshotBandolier : ComboAccessory
	{
		protected override int[] Parts => new[] { ModContent.ItemType<Bandolier>(), ModContent.ItemType<MeridianLine>() };
		protected override int Rarity => ItemRarityID.Red;
		protected override (int item, int stack) Extra => (ItemID.FragmentVortex, 8);
		protected override void Synergy(Player player, ComboPlayer c) { player.GetCritChance(DamageClass.Ranged) += 8; }
	}
}
