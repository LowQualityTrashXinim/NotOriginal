using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Projectiles.Elements
{
	/// <summary>Outlander's Frost: a star of rime. Your hits knock splinters off it.</summary>
	public class FrostStar : Familiar
	{
		protected override int Life => 900;
		protected override Way Way => Way.Follow;
		protected override int Every => 0;

		protected override void Tick(Player p, int t) {
			Projectile.rotation += 0.03f;
		}

		public override void Struck(NPC n, ElementShot s) {
			if (!Answers(s, 60)) return;
			BlastAt(n.Center, 2.5f, 0.5f, 1f);
			Arm.stacks = Math.Min(8, Arm.stacks + (Star(2) ? 2 : 1));
		}
	}
}
