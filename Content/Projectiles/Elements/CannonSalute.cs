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
	/// <summary>Rosethorn Parasol's burst: a gun carriage in the sky that fires for 12 seconds.</summary>
	public class CannonSalute : ArmEntity
	{
		protected override int Life => 720;
		int gift;

		protected override void Step(Player p, int t) {
			Projectile.Center = Vector2.Lerp(Projectile.Center, p.Center - new Vector2(0f, 110f), 0.08f);
			if (gift > 0) gift--;
			var near = Near(p.Center, 34f);
			if (near.Count > 0) Projectile.spriteDirection = near[0].Center.X > Projectile.Center.X ? 1 : -1;
			if (t % 48 == 0 && near.Count > 0) Fire(Main.rand.Next(near));
		}

		public void Fire(NPC n) {
			if (!Mine) return;
			SoundEngine.PlaySound(SoundID.Item61 with { Volume = 0.6f }, Projectile.Center);
			BlastAt(n.Center, 4.5f, 0.95f, 4f);
			if (Star(4)) {
				ElementNPC k = ElementNPC.Of(n);
				k.weak = Element.Stone;
				k.weakTime = 480;
			}
			if (gift > 0) return;
			gift = 144;
			ArmState s = Owner.GetModPlayer<ElementPlayer>().State(Tag.arm);
			s.stacks = Math.Min(6, s.stacks + 1);
		}
	}
}
