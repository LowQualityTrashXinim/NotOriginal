using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using NotOriginal.Content.Buffs.Elements;
using NotOriginal.Content.Projectiles.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	/// <summary>Fire greatsword of a musician whose encore has flames in it.</summary>
	public class RiotOfStrings : ElementalArm
	{
		public override Element Element => Element.Fire;
		public override Grip Grip => Grip.Greatsword;
		public override ArmStyle Style => ArmStyle.Guardian;
		protected override int Speed => 31;
		protected override float SkillCooldown => 16f;
		protected override float BurstCooldown => 15f;
		public override int Combo => 4;
		protected override int ChargedMana => 12;
		protected override float ChargedTime => 1.3f;

		public override int Stars => 4;

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			Blast(p, p.Center, 6f, 1.7f, Attack.Skill, Element, 6f);
			int hit = Math.Min(3, Near(p.Center, 6f).Count);
			E(p).Shield(p.statLifeMax2 * (12 + 4 * hit) / 100, 720);
			s.clock[1] = 720;
			Sound(SoundID.Item47, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Blast(p, p.Center, 7f, 3.2f, Attack.Burst, Element.None, 8f);
			for (int i = 1; i <= 4; i++) Later(p, i * 12, () => Blast(p, p.Center, 6f, 0.35f, Attack.Burst, Element, 1f));
			Sound(SoundID.Item47, p.Center);
		}

		public override void HoldArm(Player p, ArmState s) {
			if (E(p).shield <= 0) return;
			E(p).element[(int)Element.None] += 0.15f;
			if (s.clock[1] > 0 && s.clock[1] % 120 == 0 && Mine(p)) Blast(p, p.Center, 6f, 0.5f, Attack.Skill, Element, 1f);
		}
	}
}
