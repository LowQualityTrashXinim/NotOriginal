using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;

namespace NotOriginal.Common.Templates
{
	public abstract class W6PotionBuff : ModBuff
	{
		public override void Update(Player player, ref int buffIndex) => Apply(player.GetModPlayer<Wave6Player>());

		protected abstract void Apply(Wave6Player p);
	}
}
