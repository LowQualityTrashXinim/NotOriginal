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

	public static class TargetingHelper
	{
		/// <summary>Finds the closest NPC that can be targeted by friendly projectiles, or null.</summary>
		public static NPC ClosestTarget(Vector2 from, float maxDistance, bool requireLineOfSight = false) {
			NPC best = null;
			float bestDist = maxDistance;
			foreach (NPC npc in Main.ActiveNPCs) {
				if (!npc.CanBeChasedBy()) {
					continue;
				}
				float d = Vector2.Distance(from, npc.Center);
				if (d < bestDist && (!requireLineOfSight || Collision.CanHitLine(from, 1, 1, npc.position, npc.width, npc.height))) {
					bestDist = d;
					best = npc;
				}
			}
			return best;
		}
	}
}
