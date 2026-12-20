using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Accessories.Combos
{
	public class ScriveningQuills : ComboAccessory
	{
		protected override int[] Parts => new[] { ModContent.ItemType<PlumeQuill>(), ModContent.ItemType<ErrantQuill>() };
		protected override int Rarity => ItemRarityID.Yellow;
		protected override (int item, int stack) Extra => (ItemID.Ectoplasm, 15);
		protected override void Synergy(Player player, ComboPlayer c) { c.scriveningQuills = true; player.GetDamage(DamageClass.Magic) += 0.08f; }
	}
}
