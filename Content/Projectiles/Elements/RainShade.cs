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
	/// <summary>Raincourt Blade's skill: a likeness of water that bursts when an enemy comes near, or after 6 seconds.</summary>
	public class RainShade : ArmEntity
	{
		protected override int Life => 360;

		protected override void Step(Player p, int t) {
			if (Main.rand.NextBool(3)) Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(12f, 22f), DustID.DungeonWater, new Vector2(0f, 1f)).noGravity = true;
			if (t > 15 && Near(Projectile.Center, 3f).Count > 0) Projectile.Kill();
		}

		public override void OnKill(int timeLeft) {
			Blast(6f, 1.6f, 5f);
			if (!Mine) return;
			ArmState s = Owner.GetModPlayer<ElementPlayer>().State(Tag.arm);
			s.stacks = Math.Min(Star(2) ? 5 : 4, s.stacks + 2);
		}
	}
}
