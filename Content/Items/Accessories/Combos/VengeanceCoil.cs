using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Accessories.Combos
{
	public class VengeanceCoil : ComboAccessory
	{
		protected override int[] Parts => new[] { ModContent.ItemType<RetaliationSpring>(), ModContent.ItemType<RetributionCoil>() };
		protected override int Rarity => ItemRarityID.Pink;
		protected override (int item, int stack) Extra => (ItemID.SoulofNight, 15);
		protected override void Synergy(Player player, ComboPlayer c) { player.statDefense += 12; player.GetDamage(DamageClass.Generic) += 0.05f; }
	}
}
