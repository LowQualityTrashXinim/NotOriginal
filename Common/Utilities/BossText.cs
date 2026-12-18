using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Chat;
using Terraria.ID;
using Terraria.Localization;

namespace NotOriginal.Common.Utilities
{
	public static class BossText
	{
		/// <summary>Shows a localized chat line to every player, in single player and multiplayer.</summary>
		public static void Say(string key, Color color) {
			if (Main.netMode == NetmodeID.SinglePlayer) {
				Main.NewText(Language.GetTextValue(key), color);
			}
			else if (Main.netMode == NetmodeID.Server) {
				ChatHelper.BroadcastChatMessage(NetworkText.FromKey(key), color);
			}
		}
	}
}
