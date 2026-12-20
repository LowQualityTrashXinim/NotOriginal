using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Accessories.Combos
{
	public class ArcaneThimble : ComboAccessory
	{
		protected override int[] Parts => new[] { ModContent.ItemType<ArcanePrism>(), ModContent.ItemType<ManaThimble>() };
		protected override int Rarity => ItemRarityID.Pink;
		protected override (int item, int stack) Extra => (ItemID.SoulofLight, 5);
		protected override void Synergy(Player player, ComboPlayer c) { player.statManaMax2 += 20; player.GetCritChance(DamageClass.Magic) += 5; }
	}
}
