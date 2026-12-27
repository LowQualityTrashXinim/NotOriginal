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
	/// <summary>Frosted Chef's Skewer's skill: a kitchen on wings that serves cold sweets to enemies for 20 seconds.</summary>
	public class ParfaitCart : ArmEntity
	{
		protected override int Life => 1200;
		int rest, orders, courses;

		protected override void Step(Player p, int t) {
			if (t == 1) {
				courses = Star(2) ? 5 : 0;
				orders = Star(6) ? 6 : 0;
			}
			if (rest > 0) rest--;
			Follow(p, 48f, -40f);
			var near = Near(Projectile.Center, 32f);
			if (t % 105 == 0 && near.Count > 0) BlastAt(near[0].Center, 3.5f, 0.75f, 2f);
		}

		public override void Struck(NPC n, ElementShot s) {
			if (rest > 0 || s.arm == Tag.arm && s.kind == Attack.Skill) return;
			if (orders > 0) {
				orders--;
				rest = 30;
				BlastAt(n.Center, 3.5f, 1.2f, 2f);
			}
			else if (courses > 0 && s.element == Element.Ice) {
				courses--;
				rest = 20;
				BlastAt(n.Center, 2f, 0.7f, 1f, false);
			}
		}
	}
}
