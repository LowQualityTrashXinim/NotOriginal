using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Projectiles.Elements
{
	/// <summary>Stormkeel Cleaver: a coat of storm. Hits jump on to others, and you take less.</summary>
	public class StormMantle : Familiar
	{
		protected override int Life => 900;
		protected override Way Way => Way.Self;
		protected override int Every => 0;
		protected override int Size => 60;

		public override void Struck(NPC n, ElementShot s) {
			if (s.kind is not (Attack.Normal or Attack.Charged) || !Answers(s, 60)) return;
			int left = 3;
			foreach (NPC o in Near(n.Center, 14f)) {
				if (o == n || left-- <= 0) continue;
				Arms.Beam(Projectile, n.Center, o.Center, 0.7f);
			}
		}

		public override void Support(Player p, ElementPlayer e) {
			p.endurance += 0.15f;
		}
	}
}
