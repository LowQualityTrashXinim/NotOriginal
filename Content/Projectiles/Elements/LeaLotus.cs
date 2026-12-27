using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Projectiles.Elements
{
	/// <summary>Outlander's Verdure: a lamp of leaves. Water makes it wider, Lightning quicker, and Fire sets it off.</summary>
	public class LeaLotus : Familiar
	{
		protected override int Life => 720;
		protected override Way Way => Way.Stay;
		protected override int Every => 0;

		Element took;
		int pulse;

		protected override void Tick(Player p, int t) {
			if (t == 1 && Star(2)) Projectile.timeLeft += 240;
			float reach = took == Element.Water ? 11f : 7f;
			Edge(reach, 2);
			if (++pulse < (took == Element.Lightning ? 40 : 66)) return;
			pulse = 0;
			if (Near(Projectile.Center, reach).Count > 0) Blast(reach, 0.7f, 1f);
		}

		public override void Struck(NPC n, ElementShot s) {
			if (took != Element.None || s.element is not (Element.Fire or Element.Water or Element.Lightning) || n.Distance(Projectile.Center) > 224f) return;
			took = s.element;
			if (took != Element.Fire) return;
			Projectile.timeLeft = 2;
			Blast(9f, 3.6f, 8f);
		}

		public override void Support(Player p, ElementPlayer e) {
			if (!Inside(p, 14f)) return;
			e.mastery += 60f;
			if (Star(6)) {
				e.element[(int)Element.Grass] += 0.12f;
				if (took != Element.None) e.element[(int)took] += 0.12f;
			}
		}
	}
}
