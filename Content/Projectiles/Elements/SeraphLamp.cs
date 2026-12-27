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
	/// <summary>Stairway of Embers' burst: a lamp for 16 seconds. When you hit, it answers with a hit of the same element.</summary>
	public class SeraphLamp : ArmEntity
	{
		protected override int Life => 960;
		int rest, left = -1;

		protected override void Step(Player p, int t) {
			if (left < 0) left = Star(1) ? 7 : 4;
			if (rest > 0) rest--;
			Follow(p, 0f, -74f);
		}

		public override void Struck(NPC n, ElementShot s) {
			if (rest > 0 || left <= 0 || !Mine) return;
			left--;
			rest = Star(1) ? 120 : 180;
			Arms.Blast(Owner, n.Center, 5f, Tag.power, Tag.arm, Star(4) ? 2.7f : 2f, s.element == Element.None ? Element.Fire : s.element, Attack.Burst, 3f);
			SoundEngine.PlaySound(SoundID.Item29 with { Volume = 0.5f }, n.Center);
		}

		public override void Support(Player p, ElementPlayer e) {
			if (Star(6)) p.GetArmorPenetration(DamageClass.Generic) += 20f;
		}
	}
}
