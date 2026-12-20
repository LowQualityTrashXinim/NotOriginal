using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Accessories.Combos
{
	public class WispSanctum : ComboAccessory
	{
		protected override int[] Parts => new[] { ModContent.ItemType<WispInAJar>(), ModContent.ItemType<WispWard>() };
		protected override int Rarity => ItemRarityID.Green;
		protected override (int item, int stack) Extra => (ModContent.ItemType<Materials.WispCinder>(), 15);
		protected override void Synergy(Player player, ComboPlayer c) { c.wispSanctum = true; player.GetDamage(DamageClass.Generic) += 0.06f; }
	}
}
