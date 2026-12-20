using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Accessories.Combos
{
	public class MarionetteOssuary : ComboAccessory
	{
		protected override int[] Parts => new[] { ModContent.ItemType<BoneRattle>(), ModContent.ItemType<PuppeteersStrings>() };
		protected override int Rarity => ItemRarityID.Lime;
		protected override (int item, int stack) Extra => (ItemID.Ectoplasm, 10);
		protected override void Synergy(Player player, ComboPlayer c) { c.marionetteOssuary = true; player.GetDamage(DamageClass.Summon) += 0.12f; }
	}
}
