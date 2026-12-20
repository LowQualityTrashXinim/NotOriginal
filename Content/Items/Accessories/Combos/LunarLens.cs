using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Accessories.Combos
{
	public class LunarLens : ComboAccessory
	{
		protected override int[] Parts => new[] { ModContent.ItemType<LookingGlass>(), ModContent.ItemType<LunarCompass>() };
		protected override int Rarity => ItemRarityID.Red;
		protected override (int item, int stack) Extra => (ItemID.LunarBar, 15);
		protected override void Synergy(Player player, ComboPlayer c) { c.lunarLens = true; player.GetCritChance(DamageClass.Generic) += 8; }
	}
}
