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
	/// <summary>Ice greatsword of a quiet diver, with a dial that goes further than it should.</summary>
	public class DiversPressureHook : ElementalArm
	{
		public override Element Element => Element.Ice;
		public override Grip Grip => Grip.Greatsword;
		public override ArmStyle Style => ArmStyle.Crusher;
		protected override int Speed => 30;
		protected override float SkillCooldown => 10f;
		protected override float BurstCooldown => 15f;
		public override int Combo => 4;
		protected override int ChargedMana => 12;
		protected override float ChargedTime => 1.3f;

		public override int Stars => 4;

		protected override bool SkillReady(Player p, ArmState s) => s.stance > 0 || s.skill <= 0;

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			if (s.stance > 0) {
				float mult = 1.2f + 0.65f * s.stacks;
				s.stance = s.stacks = 0;
				s.skill = Cool(p, SkillCooldown);
				Blast(p, p.Center + aim * 50f, 6f, mult, Attack.Skill, Element, 8f);
				Sound(SoundID.Item14, p.Center);
				return;
			}
			s.stance = 600;
			s.stacks = 0;
			Swing(p, aim, SwingMode.Thrust, 1.3f, Attack.Skill, 16, 1.2f, Element, true);
			Sound(SoundID.Item1, p.Center);
		}

		public override void StanceEnd(Player p, ArmState s) {
			s.stacks = 0;
			s.skill = Cool(p, SkillCooldown);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Blast(p, p.Center, 8f, 2.6f, Attack.Burst, Element, 7f);
			if (s.stance <= 0) s.skill = 0;
			s.clock[1] = 600;
			Sound(SoundID.Item84, p.Center);
		}

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			ArmState s = S(p);
			if (s.clock[2] > 0) m.SourceDamage += 0.3f;
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			ArmState s = S(p);
			if (s.stance <= 0 || shot.kind != Attack.Normal || s.time > 0) return;
			s.time = 10;
			s.stacks = Math.Min(4, s.stacks + (s.clock[1] > 0 ? 2 : 1));
		}

		public override void AnyReaction(Player p, ArmState s, Reaction r, Element with, NPC target) {
			if (r == Reaction.Shatter) s.clock[2] = 300;
		}

		public override (int now, int max) Gauge(Player p, ArmState s) => (s.stacks, s.stance > 0 ? 4 : 0);
	}
}
