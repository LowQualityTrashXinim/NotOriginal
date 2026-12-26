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
	/// <summary>Hymn of Breezes' burst: for 8 seconds, drags enemies in and cuts them. Takes on an element it finds on them.</summary>
	public class GaleEye : ArmEntity
	{
		protected override int Life => 480;
		protected override int Size => 64;
		protected override bool Bob => false;
		Element taken;

		protected override void Step(Player p, int t) {
			Projectile.velocity *= 0.95f;
			Projectile.rotation += 0.25f;
			if (taken == Element.None && t % 10 == 0) taken = Absorb(8f);
			ElementalArm.Pull(Projectile.Center, 20f, 11f);
			for (int i = 0; i < 3; i++) {
				Vector2 off = Main.rand.NextVector2CircularEdge(1f, 1f) * Main.rand.NextFloat(40f, 140f);
				Dust.NewDustPerfect(Projectile.Center + off, W5.DustOf(ElementInfo.StyleOf(taken == Element.None || i > 0 ? Element.Wind : taken)), off.RotatedBy(2.2f) * 0.05f, 80, default, 1.2f).noGravity = true;
			}
			if (t % 24 != 0 || !Mine) return;
			Blast(8f, 0.5f, 0f, false);
			if (taken != Element.None) Arms.Blast(p, Projectile.Center, 8f, Tag, 0.3f, taken, Attack.Burst, 0f);
		}
	}
}
