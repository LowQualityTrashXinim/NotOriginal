using System;
using Microsoft.Xna.Framework;
using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Projectiles.Elements
{
	/// <summary>How a <see cref="Familiar"/> moves.</summary>
	public enum Way { Follow, Stay, Orbit, Chase, Self }

	/// <summary>
	/// Most of what 4 star kits leave behind: something that moves in one way and does one thing every so often. Override Act for
	/// what it does, or Struck to answer your hits.
	/// </summary>
	public abstract class Familiar : ArmEntity
	{
		protected virtual Way Way => Way.Follow;
		/// <summary>Ticks between two acts. 0: it never acts by itself.</summary>
		protected virtual int Every => 90;
		protected virtual float Tiles => 4f;
		protected virtual float Mult => 0.6f;
		/// <summary>How close an enemy has to be, in tiles.</summary>
		protected virtual float See => 30f;

		/// <summary>Counts down by itself, for answers to your hits.</summary>
		protected int rest;

		/// <summary>True once every so many ticks, and never for its own hits.</summary>
		protected bool Answers(ElementShot s, int ticks) {
			if (rest > 0 || s.arm == Tag.arm && s.kind == Tag.kind) return false;
			rest = ticks;
			return true;
		}

		protected virtual void Act(Player p, NPC n) => BlastAt(n.Center, Tiles, Mult, 2f);
		protected virtual void Tick(Player p, int t) { }

		protected override void Step(Player p, int t) {
			if (rest > 0) rest--;
			var near = Near(Projectile.Center, See);
			switch (Way) {
				case Way.Follow: Follow(p, 46f, -44f); break;
				case Way.Self: Projectile.Center = p.Center; break;
				case Way.Orbit:
					Projectile.Center = p.Center + (t * 0.09f).ToRotationVector2() * 84f;
					Projectile.rotation += 0.15f;
					break;
				case Way.Chase:
					Vector2 to = near.Count > 0 ? near[0].Center + new Vector2(near[0].Center.X > Projectile.Center.X ? -36f : 36f, 0f) : p.Center + new Vector2(-p.direction * 46f, -4f);
					Projectile.Center = Vector2.Lerp(Projectile.Center, to, 0.08f);
					Projectile.spriteDirection = near.Count > 0 && near[0].Center.X < Projectile.Center.X ? -1 : 1;
					break;
			}
			Tick(p, t);
			if (Every > 0 && t % Every == 0 && near.Count > 0) Act(p, near[0]);
		}
	}
}
