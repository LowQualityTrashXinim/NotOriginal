using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Projectiles.Elements
{
	/// <summary>Outlander's Gale: a tornado that wanders off, takes enemies along and picks up an element.</summary>
	public class WanderingTornado : Familiar
	{
		protected override int Life => 360;
		protected override Way Way => Way.Self;
		protected override int Every => 0;
		protected override int Size => 60;

		protected override void Tick(Player p, int t) {
			if (t == 1) Projectile.ai[0] = p.direction * 3.2f;
			Projectile.Center = (t == 1 ? p.Center : last) + new Vector2(Projectile.ai[0], 0f);
			last = Projectile.Center;
			Projectile.spriteDirection = t / 6 % 2 == 0 ? 1 : -1;
			ElementalArm.Pull(Projectile.Center, 13f, 8f);
			if (t % 30 != 0) return;
			Blast(5f, 0.55f, 0f);
			Element e = Absorb(8f);
			if (e is not (Element.Fire or Element.Water or Element.Ice or Element.Lightning)) return;
			if (Mine) Arms.Blast(p, Projectile.Center, 5f, Tag.power, Tag.arm, 0.25f, e, Attack.Burst, 0f);
			if (Star(6)) foreach (NPC n in Near(Projectile.Center, 7f)) Weaken(n, t % 60 == 0 ? e : Element.Wind, 240);
		}

		Vector2 last;
	}
}
