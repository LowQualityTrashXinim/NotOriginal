using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Accessories.Combos
{
	public class MarbleBastion : ComboAccessory
	{
		protected override int[] Parts => new[] { ModContent.ItemType<GraniteCore>(), ModContent.ItemType<MarbleLaurel>() };
		protected override int Rarity => ItemRarityID.Blue;
		protected override (int item, int stack) Extra => (ItemID.MarbleBlock, 20);
		protected override void Synergy(Player player, ComboPlayer c) { player.statDefense += 4; player.GetDamage(DamageClass.Generic) += 0.04f; }
	}
}
