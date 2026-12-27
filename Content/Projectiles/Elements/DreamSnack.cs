using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;

namespace NotOriginal.Content.Projectiles.Elements
{
	/// <summary>A sweet from the tapir: heals you when you need it, bursts when you don't.</summary>
	public class DreamSnack : ArmEntity
	{
		protected override int Life => 300;
		protected override int Size => 20;

		protected override void Step(Player p, int t) {
			Projectile.velocity.Y = Math.Min(3f, Projectile.velocity.Y + 0.15f);
			Projectile.velocity.X *= 0.97f;
			if (Collision.SolidCollision(Projectile.position, 20, 24)) Projectile.velocity.Y = 0f;
			float far = p.Distance(Projectile.Center);
			if (t < 25 || far > 100f) return;
			Projectile.velocity = (p.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * 9f;
			if (far > 24f || !Mine) return;
			if (p.statLife < p.statLifeMax2 * 0.7f) {
				Holder.Heal(p.statLifeMax2 * 0.05f);
				if (Star(4)) Blast(5f, 0.9f, 3f);
				Projectile.ai[0] = 1f;
			}
			if (Star(4)) p.statMana = Math.Min(p.statManaMax2, p.statMana + 10);
			Projectile.Kill();
		}

		public override void OnKill(int timeLeft) {
			if (Projectile.ai[0] == 0f) Blast(5f, 0.9f, 3f);
		}
	}
}
