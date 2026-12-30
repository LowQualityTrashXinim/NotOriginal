using System;
using Microsoft.Xna.Framework;
using Terraria;

namespace NotOriginal.Common.Utilities
{
	/// <summary>
	/// Whether something is behind a wall. Platforms and open doors don't block; blocks and closed doors do.
	/// </summary>
	public static class Sight
	{
		static bool Solid(Vector2 at) => Collision.SolidCollision(at - Vector2.One, 2, 2);

		static bool Line(Vector2 from, Vector2 to) => Collision.CanHitLine(from, 1, 1, to, 1, 1);

		/// <summary>True if the middle, head or feet of `target` can be reached from `from` without crossing a block.</summary>
		public static bool Clear(Vector2 from, Rectangle target) {
			if (Solid(from)) from.Y -= 16f; // things on the floor are often centred right on its surface
			if (Solid(from)) return false;
			Vector2 c = target.Center.ToVector2();
			return Line(from, c) || Line(from, new Vector2(c.X, target.Top + 6f)) || Line(from, new Vector2(c.X, target.Bottom - 6f));
		}

		/// <summary>How far a straight line gets before it meets a block, up to `max` pixels.</summary>
		public static float Reach(Vector2 from, float angle, float max) {
			Vector2 step = angle.ToRotationVector2() * 8f;
			Vector2 at = from;
			for (float d = 0f; d < max; d += 8f, at += step) {
				if (Solid(at)) return d;
			}
			return max;
		}

		/// <summary>The point nearest to `at` that `target` can be reached from, for marks placed ahead of or around a player.</summary>
		public static Vector2 Near(Vector2 at, Rectangle target) {
			Vector2 c = target.Center.ToVector2();
			for (float t = 0f; t < 1f; t += 0.125f) {
				Vector2 p = Vector2.Lerp(at, c, t);
				if (Clear(p, target)) return p;
			}
			return c;
		}

		/// <summary>
		/// Where something falling on (x, y) can start: as high as `height` above, or just under the ceiling if that's
		/// lower. False if that column is rock at this height.
		/// </summary>
		public static bool Above(float x, float y, float height, out Vector2 start) {
			start = new Vector2(x, y);
			for (int i = 0; i < 6 && Solid(start); i++) start.Y -= 16f; // uneven ground
			if (Solid(start)) return false;
			start.Y -= Math.Max(0f, Reach(start, -MathHelper.PiOver2, height) - 16f);
			return true;
		}
	}
}
