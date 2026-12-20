using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Accessories.Combos
{
	public class GhostVeil : ComboAccessory
	{
		protected override int[] Parts => new[] { ModContent.ItemType<AmbushersVeil>(), ModContent.ItemType<MirageCloak>() };
		protected override int Rarity => ItemRarityID.Green;
		protected override (int item, int stack) Extra => (ItemID.Silk, 30);
		protected override void Synergy(Player player, ComboPlayer c) { c.ghostVeil = true; player.GetCritChance(DamageClass.Generic) += 10; player.moveSpeed += 0.1f; }
	}
}
