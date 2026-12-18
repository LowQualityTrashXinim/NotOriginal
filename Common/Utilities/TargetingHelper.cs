using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Chat;
using Terraria.ID;
using Terraria.Localization;

namespace NotOriginal.Common.Utilities
{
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
