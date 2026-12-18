using Terraria;
using Terraria.ModLoader;
using NotOriginal.Common.Players;

namespace NotOriginal.Common.Templates
{
	public abstract class PotionBuff : ModBuff
	{
		public override void Update(Player player, ref int buffIndex) {
			Apply(player.GetModPlayer<PotionPlayer>(), player);
		}

		protected abstract void Apply(PotionPlayer potions, Player player);
	}
}
