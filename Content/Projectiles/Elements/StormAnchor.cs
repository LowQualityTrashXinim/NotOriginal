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
	/// <summary>Palace Anchor's skill: an anchor of storm for 20 seconds. Your Lightning and Ice hits call it down, once every 1.5 seconds.</summary>
	public class StormAnchor : ArmEntity
	{
		protected override int Life => 1200;
		int rest;

		protected override void Step(Player p, int t) {
			if (rest > 0) rest--;
			Follow(p, 44f, -46f);
		}

		public override void Struck(NPC n, ElementShot s) {
			if (s.element is not (Element.Lightning or Element.Ice) || rest > 0) return;
			rest = 90;
			BlastAt(n.Center, 4.5f, 0.75f, 3f);
			Weaken(n, Element.Lightning, 180);
			Arm.stacks = Math.Min(10, Arm.stacks + 1);
		}

		public override void Support(Player p, ElementPlayer e) {
			if (Star(6)) e.starBoost += 0.3f;
		}
	}
}
