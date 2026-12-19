using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.GlobalProjectiles;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Common.Utilities
{
	/// <summary>Small shared helpers for wave 7 weapons.</summary>
	public static class W7
	{
		/// <summary>
		/// For held (channelled) projectiles: keeps the owner using the item and the projectile alive, and spends the item's mana
		/// every <paramref name="manaEvery"/> ticks. Returns false (and kills the projectile) when the channel ends.
		/// </summary>
		public static bool Channel(Projectile p, int manaEvery) {
			Player owner = Main.player[p.owner];
			if (!owner.channel || owner.dead || owner.noItems || owner.CCed) {
				p.Kill();
				return false;
			}
			if (manaEvery > 0 && ++p.localAI[1] % manaEvery == 0 && p.owner == Main.myPlayer && !owner.CheckMana(owner.HeldItem, -1, true)) {
				p.Kill();
				return false;
			}
			owner.itemTime = owner.itemAnimation = 2;
			p.timeLeft = 2;
			owner.ChangeDir(Main.MouseWorld.X > owner.Center.X ? 1 : -1);
			owner.itemRotation = (Main.MouseWorld - owner.Center).ToRotation() * owner.direction + (owner.direction == -1 ? MathHelper.Pi : 0f);
			return true;
		}

		/// <summary>Mouse position, synced from the owner (only the owner's client knows the real cursor).</summary>
		public static Vector2 Cursor(Projectile p) {
			if (p.owner == Main.myPlayer) {
				Vector2 m = Main.MouseWorld;
				if (Vector2.DistanceSquared(m, new Vector2(p.ai[1], p.ai[2])) > 4f) {
					p.ai[1] = m.X;
					p.ai[2] = m.Y;
					p.netUpdate = true;
				}
			}
			return new Vector2(p.ai[1], p.ai[2]);
		}

		/// <summary>True if there's a clear line (no solid tiles) between two points.</summary>
		public static bool Sees(Vector2 from, Vector2 to) => Collision.CanHitLine(from, 1, 1, to, 1, 1);

		/// <summary>
		/// Finds open air with a clear line to <paramref name="target"/>, for ranged minions that lost their line of sight.
		/// Searches rings around the target from 4 tiles out to <paramref name="maxRadius"/>, and returns the valid spot closest to
		/// <paramref name="from"/> on the nearest ring that has one, or null if there's none.
		/// </summary>
		public static Vector2? FindFiringSpot(Vector2 target, Vector2 from, float maxRadius) {
			for (float r = 64f; r <= maxRadius; r += 32f) {
				Vector2? best = null;
				float bestDist = float.MaxValue;
				int samples = Math.Max(12, (int)(r / 16f));
				for (int i = 0; i < samples; i++) {
					Vector2 spot = target + (MathHelper.TwoPi * i / samples).ToRotationVector2() * r;
					if (spot.X < 16 * 40 || spot.Y < 16 * 40 || spot.X > Main.maxTilesX * 16 - 16 * 40 || spot.Y > Main.maxTilesY * 16 - 16 * 40) {
						continue;
					}
					if (Collision.SolidCollision(spot - new Vector2(14f), 28, 28) || !Sees(spot, target)) {
						continue;
					}
					float d = Vector2.DistanceSquared(spot, from);
					if (d < bestDist) {
						bestDist = d;
						best = spot;
					}
				}
				if (best != null) {
					return best;
				}
			}
			return null;
		}
	}
}
