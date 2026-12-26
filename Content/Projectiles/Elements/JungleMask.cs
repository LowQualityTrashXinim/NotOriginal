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
	/// <summary>Vinehook Cleaver's burst: a grinning wooden mask that breathes on enemies for 15 seconds.</summary>
	public class JungleMask : ArmEntity
	{
		protected override int Life => 900;

		protected override void Step(Player p, int t) {
			Projectile.Center = Vector2.Lerp(Projectile.Center, p.Center + new Vector2(-p.direction * 44f, -58f), 0.12f);
			var near = Near(Projectile.Center, 30f);
			if (near.Count > 0) Projectile.spriteDirection = near[0].Center.X > Projectile.Center.X ? 1 : -1;
			if (t % 130 != 0 || near.Count == 0 || !Mine) return;
			Vector2 dir = (near[0].Center - Projectile.Center).SafeNormalize(Vector2.UnitX);
			for (int i = 0; i < 24; i++) Dust.NewDustPerfect(Projectile.Center, DustID.JungleGrass, dir.RotatedByRandom(0.3f) * Main.rand.NextFloat(4f, 14f), 0, default, 1.6f).noGravity = true;
			for (int i = 1; i <= 3; i++) BlastAt(Projectile.Center + dir * i * 90f, 4f, Star(4) ? 0.85f : 0.5f, 2f, i == 1);
			SoundEngine.PlaySound(SoundID.Item34, Projectile.Center);
		}
	}
}
