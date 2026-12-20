using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Accessories.Combos
{
	public class VenomousGrip : ComboAccessory
	{
		protected override int[] Parts => new[] { ModContent.ItemType<TitanGrip>(), ModContent.ItemType<VenomGland>() };
		protected override int Rarity => ItemRarityID.Pink;
		protected override (int item, int stack) Extra => (ItemID.SoulofNight, 15);
		protected override void Synergy(Player player, ComboPlayer c) { c.venomousGrip = true; player.GetCritChance(DamageClass.Melee) += 12; }
	}
}
