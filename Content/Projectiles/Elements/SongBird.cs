using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Projectiles.Elements
{
	/// <summary>Nightingale Lance: a bird that sings along with every Stone hit, 21 times.</summary>
	public class SongBird : Familiar
	{
		protected override int Life => 1200;
		protected override Way Way => Way.Follow;
		protected override int Every => 0;

		int left = 21;

		public override void Struck(NPC n, ElementShot s) {
			if (s.element != Element.Stone || s.kind == Attack.Reaction || left <= 0 || !Answers(s, 12)) return;
			left--;
			BlastAt(n.Center, 2.5f, 0.4f + 0.0008f * Holder.mastery, 1f, false);
			if (left <= 0) Projectile.Kill();
		}
	}
}
