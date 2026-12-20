using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Accessories.Combos
{
	public class ChampionsSash : ComboAccessory
	{
		protected override int[] Parts => new[] { ModContent.ItemType<DuelistsSash>(), ModContent.ItemType<ChallengeGauntlet>() };
		protected override int Rarity => ItemRarityID.Pink;
		protected override (int item, int stack) Extra => (ItemID.SoulofMight, 15);
		protected override void Synergy(Player player, ComboPlayer c) { player.statDefense += 12; player.GetDamage(DamageClass.Generic) += 0.08f; }
	}
}
