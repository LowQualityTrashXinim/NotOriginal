using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Accessories.Combos
{
	public class MycelialHeart : ComboAccessory
	{
		protected override int[] Parts => new[] { ModContent.ItemType<MycelialLocket>(), ModContent.ItemType<MycelialNetwork>() };
		protected override int Rarity => ItemRarityID.Green;
		protected override (int item, int stack) Extra => (ItemID.GlowingMushroom, 40);
		protected override void Synergy(Player player, ComboPlayer c) { player.lifeRegen += 4; player.GetDamage(DamageClass.Generic) += 0.08f; }
	}
}
