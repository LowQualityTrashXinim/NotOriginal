using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Common.Players
{
	public class UmbralPlayer : ModPlayer
	{
		public bool umbral;

		public override void ResetEffects() => umbral = false;

		public override void UpdateBadLifeRegen() {
			if (umbral) {
				if (Player.lifeRegen > 0) {
					Player.lifeRegen = 0;
				}
				Player.lifeRegenTime = 0;
				Player.lifeRegen -= 60;
			}
		}
	}
}
