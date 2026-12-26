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
	/// <summary>A stream of water from your hand to the cursor, for Bubbling Dosage's burst and Sovereign Tidecall's charged attack.</summary>
	public class TideStream : ArmEntity
	{
		protected override int Life => 150;
		protected override int Size => 16;
		/// <summary>Damage of each of the 10 hits a second, and reach in tiles.</summary>
		public float mult = 0.4f, reach = 40f;
		float angle;

		protected override void Step(Player p, int t) {
			Projectile.Center = p.MountedCenter;
			if (Mine) {
				float want = (Main.MouseWorld - p.MountedCenter).ToRotation();
				angle = t == 1 ? want : angle.AngleLerp(want, 0.12f);
			}
			Projectile.rotation = angle;
			p.ChangeDir(Math.Cos(angle) >= 0 ? 1 : -1);
			p.itemTime = p.itemAnimation = 2;
			Vector2 dir = angle.ToRotationVector2();
			for (int i = 0; i < 6; i++) Dust.NewDustPerfect(p.MountedCenter + dir * Main.rand.NextFloat(20f, reach * 16f), DustID.DungeonWater, dir * 5f + Main.rand.NextVector2Circular(1.5f, 1.5f), 60, default, 1.4f).noGravity = true;
			if (t % 6 != 0 || !Mine) return;
			Arms.Beam(Projectile, p.MountedCenter + dir * 16f, p.MountedCenter + dir * reach * 16f, mult);
			if (t % 48 == 0) SoundEngine.PlaySound(SoundID.Item13, p.Center);
		}

		public override bool PreDraw(ref Color lightColor) {
			Vector2 a = Owner.MountedCenter + angle.ToRotationVector2() * 18f, b = Owner.MountedCenter + angle.ToRotationVector2() * reach * 16f;
			float w = 1f + 0.12f * (float)Math.Sin(Main.GameUpdateCount * 0.6f);
			float fade = Math.Min(1f, Projectile.timeLeft / 12f);
			W5.DrawLine(a, b, new Color(30, 90, 220, 0) * 0.6f * fade, 34f * w);
			W5.DrawLine(a, b, new Color(90, 170, 255, 0) * 0.8f * fade, 20f * w);
			W5.DrawLine(a, b, new Color(230, 245, 255, 0) * fade, 7f * w);
			return false;
		}
	}
}
