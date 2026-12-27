using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Projectiles.Elements
{
	/// <summary>Curtain-Call Banner: a banner from the stage. Normal hits land harder under it, as hard as you are tough.</summary>
	public class OperaFlag : Familiar
	{
		protected override int Life => 720;
		protected override Way Way => Way.Follow;
		protected override int Every => 0;

		int left = 20;

		public override void Struck(NPC n, ElementShot s) {
			if (s.kind != Attack.Normal || left <= 0 || !Answers(s, 15)) return;
			left--;
			if (Mine) Arms.Blast(Owner, n.Center, 2f, Math.Max(1, (int)(Owner.statDefense * 0.8f)), Tag.arm, 1f, Element.Stone, Attack.Burst, 1f, applies: false);
			if (left <= 0) Projectile.Kill();
		}
	}
}
