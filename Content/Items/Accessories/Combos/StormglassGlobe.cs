using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Accessories.Combos
{
	public class StormglassGlobe : ComboAccessory
	{
		protected override int[] Parts => new[] { ModContent.ItemType<TidepoolCharm>(), ModContent.ItemType<Snowglobe>() };
		protected override int Rarity => ItemRarityID.LightPurple;
		protected override (int item, int stack) Extra => (ItemID.SoulofLight, 15);
		protected override void Synergy(Player player, ComboPlayer c) { player.statDefense += 10; player.GetDamage(DamageClass.Generic) += 0.06f; }
	}
}
