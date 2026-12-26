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
	/// <summary>First Snow's burst: a slow storm of blades for 5 seconds that bursts at the end.</summary>
	public class SnowSquall : ArmEntity
	{
		protected override int Life => 300;
		protected override int Size => 80;
		protected override bool Bob => false;

		protected override void Step(Player p, int t) {
			Projectile.rotation += 0.35f;
			for (int i = 0; i < 3; i++) Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(80f, 80f), DustID.IceTorch, Main.rand.NextVector2Circular(3f, 3f), 0, default, 1.4f).noGravity = true;
			if (t % 15 == 0) Blast(5.5f, 0.8f, 0f, t % 45 == 0);
		}

		public override void OnKill(int timeLeft) => Blast(8f, 1.8f, 6f);
	}
}
