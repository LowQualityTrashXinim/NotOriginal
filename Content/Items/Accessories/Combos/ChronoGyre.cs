using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Accessories.Combos
{
	public class ChronoGyre : ComboAccessory
	{
		protected override int[] Parts => new[] { ModContent.ItemType<SandTimer>(), ModContent.ItemType<Gyroscope>() };
		protected override int Rarity => ItemRarityID.Yellow;
		protected override (int item, int stack) Extra => (ModContent.ItemType<Materials.CogAlloy>(), 25);
		protected override void Synergy(Player player, ComboPlayer c) { c.chronoGyre = true; player.GetAttackSpeed(DamageClass.Generic) += 0.18f; }
	}
}
