using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;

namespace NotOriginal.Common.Templates
{
	public abstract class W5PotionBuff : ModBuff
	{
		public override void Update(Player player, ref int buffIndex) {
			Apply(player.GetModPlayer<Wave5Player>());
		}

		protected abstract void Apply(Wave5Player p);
	}
}
