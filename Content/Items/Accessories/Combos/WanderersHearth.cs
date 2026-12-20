using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Accessories.Combos
{
	public class WanderersHearth : ComboAccessory
	{
		protected override int[] Parts => new[] { ModContent.ItemType<MushroomCharm>(), ModContent.ItemType<RootedSandals>() };
		protected override int Rarity => ItemRarityID.Blue;
		protected override (int item, int stack) Extra => (ItemID.Mushroom, 30);
		protected override void Synergy(Player player, ComboPlayer c) { c.wanderersHearth = true; player.statDefense += 2; }
	}
}
