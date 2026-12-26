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
	/// <summary>Sleight of Flame's burst: 3 seconds of running about in sparks, then fireworks and a hat.</summary>
	public class SparkParade : ArmEntity
	{
		protected override int Life => 180;

		protected override void Step(Player p, int t) {
			Projectile.Center = p.Center - new Vector2(0f, 50f);
			Projectile.rotation += 0.1f;
			for (int i = 0; i < 2; i++) Dust.NewDustPerfect(p.Center + Main.rand.NextVector2Circular(16f, 22f), DustID.Torch, -p.velocity * 0.3f, 0, default, 1.6f).noGravity = true;
			if (t % 20 != 0) return;
			var near = Near(p.Center, 9f);
			for (int i = 0; i < Math.Min(3, near.Count); i++) BlastAt(near[i].Center, 2.5f, 0.8f, 2f);
		}

		public override void Support(Player p, ElementPlayer e) {
			p.moveSpeed += 0.6f;
			p.maxRunSpeed += 4f;
			p.accRunSpeed += 4f;
			p.endurance += 0.1f;
		}

		public override void OnKill(int timeLeft) {
			if (!Mine) return;
			Arms.Blast(Owner, Owner.Center, 9f, Tag, 2.8f, Element.Fire, Attack.Burst, 7f);
			Projectile h = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Owner.Center - new Vector2(0f, 20f), Vector2.Zero, ModContent.ProjectileType<TopHat>(), 0, 0f, Projectile.owner);
			h.GetGlobalProjectile<ElementShot>().Copy(Tag);
			ArmState s = Owner.GetModPlayer<ElementPlayer>().State(Tag.arm);
			s.stacks = Math.Min(5, s.stacks + 1);
		}
	}
}
