using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Projectiles.Elements
{
	/// <summary>Bookshop Rapier: normal hits of any elemental weapon bring down swords of rain.</summary>
	public class RainLeaves : Familiar
	{
		protected override int Life => 900;
		protected override Way Way => Way.Follow;
		protected override int Every => 0;

		public override void Struck(NPC n, ElementShot s) {
			if (s.kind != Attack.Normal || !Answers(s, 48)) return;
			for (int i = 0; i < 2; i++) {
				NPC target = n;
				Arms.Later(Owner, 1 + i * 8, () => { if (target.active) BlastAt(target.Center, 2f, 0.5f, 1f); });
			}
		}
	}
}
