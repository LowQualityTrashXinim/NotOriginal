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
	/// <summary>Obsidian Psalter's skill: an owl of dark glass that brings down frost for 15 seconds.</summary>
	public class FrostOwl : ArmEntity
	{
		protected override int Life => 900;
		int blades, rest;

		protected override void Step(Player p, int t) {
			if (t == 1) blades = Star(1) ? 10 : 0;
			if (rest > 0) rest--;
			Follow(p, 46f, -58f);
			var near = Near(Projectile.Center, 30f);
			if (near.Count == 0) return;
			if (t % 60 == 0) BlastAt(near[0].Center, 5f, 0.45f, 0f);
			if (Star(4) && t % 300 == 0) BlastAt(near[0].Center, 6f, 1.8f, 4f);
		}

		public override void Struck(NPC n, ElementShot s) {
			if (blades <= 0 || rest > 0 || s.arm == Tag.arm && s.kind == Attack.Skill) return;
			blades--;
			rest = 15;
			BlastAt(n.Center, 2f, 0.5f, 0f, false);
		}

		public override void Support(Player p, ElementPlayer e) {
			if (Star(2)) e.mastery += 80f;
			if (!Star(6)) return;
			e.element[(int)Element.Fire] += 0.25f;
			e.element[(int)Element.Water] += 0.25f;
		}
	}
}
