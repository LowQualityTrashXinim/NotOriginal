using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Common.Utilities
{
	/// <summary>Server-side pull used by whirlpools and the Gravity Well. Moves non-boss enemies directly so their own AI can't undo it.</summary>
	public static class W5Pull
	{
		public static void PullNonBosses(Vector2 center, float range, float strength) {
			if (Main.netMode == NetmodeID.MultiplayerClient) {
				return;
			}
			foreach (NPC npc in Main.ActiveNPCs) {
				if (!npc.CanBeChasedBy() || npc.boss || NPCID.Sets.ShouldBeCountedAsBoss[npc.type] || npc.knockBackResist <= 0f) {
					continue;
				}
				Vector2 d = center - npc.Center;
				float dist = d.Length();
				if (dist < range && dist > 8f) {
					npc.position += d / dist * Math.Min(strength, dist);
					if (Main.GameUpdateCount % 12 == 0) {
						npc.netUpdate = true;
					}
				}
			}
		}
	}
}
