using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Accessories.Combos
{
	public class MisersTooth : ComboAccessory
	{
		protected override int[] Parts => new[] { ModContent.ItemType<GoldTooth>(), ModContent.ItemType<MagpieFeather>() };
		protected override int Rarity => ItemRarityID.Blue;
		protected override (int item, int stack) Extra => (ItemID.GoldCoin, 5);
		protected override void Synergy(Player player, ComboPlayer c) { c.misersTooth = true; player.GetCritChance(DamageClass.Generic) += 4; }
	}
}
