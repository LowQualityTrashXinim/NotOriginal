using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Common.Templates
{
	/// <summary>Shared ground movement for walking bosses: walk, jump when blocked, and fly back if stuck or left far behind.</summary>
	public abstract class W6GroundBoss : W6BossBase
	{
		protected bool Grounded => NPC.velocity.Y == 0f && !NPC.noTileCollide;
		protected bool flying;

		/// <summary>Returns true while the boss is flying back toward the player (skip attacks that tick).</summary>
		protected bool HandleStuck(Player player) {
			float dist = Vector2.Distance(player.Center, NPC.Center);
			if (!flying && (dist > 1100f || (NPC.position.Y > player.position.Y + 600f))) {
				flying = true;
			}
			if (flying) {
				NPC.noTileCollide = true;
				NPC.noGravity = true;
				HoverTo(player.Center + new Vector2(0, -120f), 14f, 0.1f);
				if (dist < 360f && !Collision.SolidCollision(NPC.position, NPC.width, NPC.height)) {
					flying = false;
					NPC.noTileCollide = false;
					NPC.noGravity = false;
				}
				return true;
			}
			NPC.noTileCollide = false;
			NPC.noGravity = false;
			return false;
		}

		protected void Walk(Player player, float speed) {
			int dir = player.Center.X < NPC.Center.X ? -1 : 1;
			NPC.velocity.X = MathHelper.Lerp(NPC.velocity.X, dir * speed, 0.1f);
			if (Grounded && (NPC.collideX || player.Bottom.Y < NPC.Top.Y - 40f) && Main.rand.NextBool(8)) {
				NPC.velocity.Y = -8.5f;
			}
		}

		/// <summary>Launches the boss so that it lands near <paramref name="target"/> after about <paramref name="ticks"/> ticks.</summary>
		protected void LeapTo(Vector2 target, float ticks) {
			Vector2 d = target - NPC.Bottom;
			float gravity = 0.3f; // vanilla NPC gravity
			NPC.velocity = new Vector2(d.X / ticks, MathHelper.Clamp(d.Y / ticks - 0.5f * gravity * ticks, -16f, -6f));
		}
	}
}
