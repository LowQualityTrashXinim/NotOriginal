using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Accessories.Combos
{
	public class MoonlitLantern : ComboAccessory
	{
		protected override int[] Parts => new[] { ModContent.ItemType<MothDustPouch>(), ModContent.ItemType<FireflyLocket>() };
		protected override int Rarity => ItemRarityID.Cyan;
		protected override (int item, int stack) Extra => (ItemID.FireflyinaBottle, 3);
		protected override void Synergy(Player player, ComboPlayer c) { c.moonlitLantern = true; player.GetCritChance(DamageClass.Generic) += 4; }
	}
}
