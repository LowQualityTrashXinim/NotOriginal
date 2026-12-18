using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Common.Templates
{
	/// <summary>
	/// Shared plumbing for the mod's state-machine bosses (wave 2 onward).
	/// ai[0] = state, ai[1] = timer, ai[2] = counter, ai[3] = phase.
	/// </summary>
	public abstract class BossBase : ModNPC
	{
		protected ref float StateRaw => ref NPC.ai[0];
		protected ref float Timer => ref NPC.ai[1];
		protected ref float Counter => ref NPC.ai[2];
		protected ref float Phase => ref NPC.ai[3];

		protected static bool IsServer => Main.netMode != NetmodeID.MultiplayerClient;

		/// <summary>Retargets if needed. Returns false (and makes the boss leave) when there is nobody to fight.</summary>
		protected bool UpdateTarget(out Player player, float maxDistance = 5000f) {
			if (NPC.target < 0 || NPC.target == 255 || Main.player[NPC.target].dead || !Main.player[NPC.target].active) {
				NPC.TargetClosest();
			}
			player = Main.player[NPC.target];
			if (player.dead || !player.active || Vector2.Distance(player.Center, NPC.Center) > maxDistance) {
				NPC.velocity.Y -= 0.3f;
				NPC.EncourageDespawn(10);
				return false;
			}
			return true;
		}

		protected void SetState(int state) {
			StateRaw = state;
			Timer = 0;
			Counter = 0;
			NPC.netUpdate = true;
		}

		protected void HoverTo(Vector2 destination, float speed, float accel) {
			Vector2 desired = destination - NPC.Center;
			float dist = desired.Length();
			desired = desired.SafeNormalize(Vector2.Zero) * Math.Min(speed, dist / 8f + 1f);
			NPC.velocity = Vector2.Lerp(NPC.velocity, desired, accel);
		}

		/// <summary>
		/// Spawns a hostile projectile on the server. <paramref name="normalDamage"/> is the damage it should deal in Normal mode
		/// (the game doubles hostile projectile damage and scales it again for Expert/Master, so we halve it here).
		/// </summary>
		protected virtual int Shoot(Vector2 position, Vector2 velocity, int type, int normalDamage, float ai0 = 0f, float ai1 = 0f, float ai2 = 0f) {
			if (!IsServer) {
				return Main.maxProjectiles;
			}
			return Projectile.NewProjectile(NPC.GetSource_FromAI(), position, velocity, type, normalDamage / 2, 0f, Main.myPlayer, ai0, ai1, ai2);
		}

		public override bool CanHitPlayer(Player target, ref int cooldownSlot) {
			cooldownSlot = ImmunityCooldownID.Bosses;
			return true;
		}

		/// <summary>Finds the top of the first solid tile at or below startY (searches 10 tiles up and 25 down).</summary>
		protected static bool TryFindGround(float worldX, float startY, out float groundY) {
			int tx = (int)(worldX / 16f);
			int startTy = (int)(startY / 16f) - 10;
			for (int ty = startTy; ty < startTy + 35; ty++) {
				if (!WorldGen.InWorld(tx, ty, 2)) {
					break;
				}
				Tile tile = Main.tile[tx, ty];
				Tile above = Main.tile[tx, ty - 1];
				if (tile.HasTile && (Main.tileSolid[tile.TileType] || Main.tileSolidTop[tile.TileType]) && !tile.IsActuated
					&& !(above.HasTile && Main.tileSolid[above.TileType] && !above.IsActuated)) {
					groundY = ty * 16f;
					return true;
				}
			}
			groundY = 0f;
			return false;
		}
	}
}
