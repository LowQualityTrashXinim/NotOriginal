using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Accessories.Combos
{
	public class HeartwoodDrum : ComboAccessory
	{
		protected override int[] Parts => new[] { ModContent.ItemType<AcornLocket>(), ModContent.ItemType<HeartbeatDrum>() };
		protected override int Rarity => ItemRarityID.Blue;
		protected override (int item, int stack) Extra => (ItemID.LifeCrystal, 3);
		protected override void Synergy(Player player, ComboPlayer c) { c.heartwoodDrum = true; player.statLifeMax2 += 20; }
	}
}
