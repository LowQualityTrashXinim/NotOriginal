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
	/// <summary>Sovereign Tidecall: a drop that heals you and makes the next stream longer.</summary>
	public class SourceDrop : ArmEntity
	{
		protected override int Life => 900;
		protected override int Size => 16;

		protected override void Step(Player p, int t) {
			Projectile.velocity *= 0.94f;
			float far = p.Distance(Projectile.Center);
			if (t < 25 || far > 170f) return;
			Projectile.velocity = (p.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * 12f;
			if (far > 22f || !Mine) return;
			ElementPlayer e = p.GetModPlayer<ElementPlayer>();
			e.Heal(p.statLifeMax2 * 0.035f);
			ArmState s = e.State(Tag.arm);
			s.charges = Math.Min(4, s.charges + 1);
			Projectile.Kill();
		}
	}
}
