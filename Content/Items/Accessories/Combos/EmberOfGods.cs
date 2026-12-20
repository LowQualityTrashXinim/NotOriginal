using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Accessories.Combos
{
	public class EmberOfGods : ComboAccessory
	{
		protected override int[] Parts => new[] { ModContent.ItemType<PrimordialEmber>(), ModContent.ItemType<GodsparkLocket>() };
		protected override int Rarity => ItemRarityID.Red;
		protected override (int item, int stack) Extra => (ItemID.LunarBar, 15);
		protected override void Synergy(Player player, ComboPlayer c) { c.emberOfGods = true; player.GetDamage(DamageClass.Generic) += 0.06f; }
	}
}
