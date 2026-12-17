using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace NotOriginal.Common.Players
{
	/// <summary>Per-player counters used by a few weapons.</summary>
	public class WeaponStatePlayer : ModPlayer
	{
		public int rapierHits;
		public int epilogueChapters;
		public int crescendoStacks;

		/// <summary>The enemy this player last hit with a non-summon attack, for the Echo Legion.</summary>
		public int lastHitNPC = -1;
		public uint lastHitTime;

		public NPC RecentTarget {
			get {
				if (lastHitNPC < 0 || Main.GameUpdateCount - lastHitTime > 180) {
					return null;
				}
				NPC npc = Main.npc[lastHitNPC];
				return npc.active && npc.CanBeChasedBy() ? npc : null;
			}
		}

		public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone) {
			lastHitNPC = target.whoAmI;
			lastHitTime = Main.GameUpdateCount;
		}

		public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone) {
			if (!proj.IsMinionOrSentryRelated) {
				lastHitNPC = target.whoAmI;
				lastHitTime = Main.GameUpdateCount;
			}
		}
	}
}
