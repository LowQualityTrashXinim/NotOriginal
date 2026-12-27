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
	/// <summary>Great Winding Key's charged attack: a clockwork gunner for 4 seconds. It runs hot: overheated, it fires half as often.</summary>
	public class ClockTurret : ArmEntity
	{
		protected override int Life => 240;
		protected override int Size => 40;
		/// <summary>Heat is time2 of the weapon: it cools by itself, 1 a tick.</summary>
		public const int Hot = 480, Max = 600;

		protected override void Step(Player p, int t) {
			Follow(p, 40f, -30f);
			Arm.time2 = Math.Min(Max, Arm.time2 + (Star(1) ? 2 : 3));
			bool hot = Arm.time2 >= Hot;
			if (!Mine) return;
			Vector2 dir = (Main.MouseWorld - Projectile.Center).SafeNormalize(Vector2.UnitX);
			Projectile.spriteDirection = dir.X > 0f ? 1 : -1;
			if (t % (hot ? 20 : 10) == 0) Arms.Beam(Projectile, Projectile.Center + dir * 18f, Projectile.Center + dir.RotatedBy(0.12f * Math.Sin(t * 0.1f)) * 420f, 0.22f);
			if (t % (hot ? 120 : 75) != 0) return;
			Arms.Beam(Projectile, Projectile.Center + dir * 18f, Projectile.Center + dir * 560f, 1.5f, true);
			SoundEngine.PlaySound(SoundID.Item91 with { Volume = 0.6f }, Projectile.Center);
			if (Star(6)) for (int i = 1; i <= 4; i++) BlastAt(Projectile.Center + dir * i * 120f, 3f, 0.35f, 1f, false);
		}

		public override void Support(Player p, ElementPlayer e) {
			if (Star(1)) e.starBoost += 0.3f;
		}
	}
}
