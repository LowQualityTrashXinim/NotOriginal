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
		protected override (int item, int stack) Extra => (ItemID.Silk, 10);
		protected override void Synergy(Player player, ComboPlayer c) { player.GetCritChance(DamageClass.Generic) += 6; player.moveSpeed += 0.05f; }
	}
}
