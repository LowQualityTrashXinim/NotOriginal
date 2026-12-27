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
	/// <summary>Wind greatsword of a grand master home from a long march: fights with all four winds, and whatever they carry.</summary>
	public class NorthwindTwinblade : ElementalArm
	{
		public override Element Element => Element.Wind;
		public override Grip Grip => Grip.Greatsword;
		public override ArmStyle Style => ArmStyle.Crusher;
		protected override int Speed => 30;
		protected override float SkillCooldown => 14f;
		protected override float BurstCooldown => 17f;
		public override int Combo => 5;
		protected override int ChargedMana => 12;
		protected override float ChargedTime => 1.2f;

		// s.charges: the element taken on, as a number (0: none yet).
		protected override Element Infusion(Player p, ArmState s) => s.stance > 0 ? Taken(s) : Element.None;
		Element Taken(ArmState s) => s.charges > 0 ? (Element)s.charges : Element;

		protected override bool SkillReady(Player p, ArmState s) => s.stance > 0 ? s.time <= 0 : s.skill <= 0;

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			p.velocity = aim * 11f;
			Swing(p, aim, SwingMode.Thrust, 1.6f, Attack.Charged, reach: 1.15f);
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			if (s.stance <= 0) {
				s.skill = Cool(p, SkillCooldown);
				s.stance = 660;
				s.time = 40;
				s.count[1] = 1;
				s.charges = (int)Found(p.Center, 24f, Element);
				p.velocity = new Vector2(aim.X * 12f, -8f);
				Later(p, 12, () => Blast(p, p.Center, 7f, 1.8f, Attack.Skill, Element, 6f));
				return;
			}
			s.time = Cool(p, C(p, 6) ? 4f : 6f);
			float more = C(p, 1) && s.count[1] > 0 ? 1.8f : 1f;
			s.count[1] = 0;
			Vector2 at = p.MountedCenter + aim * 60f;
			Swing(p, aim, SwingMode.Down, 0.5f, Attack.Skill, 14, 1.2f);
			Blast(p, at, 7f, 1.6f * more, Attack.Skill, Taken(s), 4f);
			Later(p, 10, () => Blast(p, at, 7f, 1.6f * more, Attack.Skill, Element, 5f));
			if (C(p, 2)) Later(p, 20, () => Blast(p, at, 8f, 1.6f, Attack.Skill, Element, 5f));
			Sound(SoundID.Item71, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Vector2 at = p.Center + aim * 60f;
			Element taken = s.stance > 0 ? Taken(s) : Found(p.Center, 24f, Element);
			Blast(p, at, 10f, 2.4f, Attack.Burst, taken, 4f);
			Later(p, 16, () => Blast(p, at, 10f, 2.6f, Attack.Burst, Element, 8f));
			if (C(p, 2)) Later(p, 30, () => Blast(p, at, 10f, 1.6f, Attack.Burst, Element, 4f));
			Sound(SoundID.Item66, at);
		}

		public override void HoldArm(Player p, ArmState s) {
			if (s.clock[4] > 0) E(p).element[(int)Element] += 0.2f;
		}

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			ArmState s = S(p);
			m.SourceDamage += 0.08f * s.count[3];
			if (C(p, 6)) m.CritDamage += 0.12f * s.count[3];
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			ArmState s = S(p);
			if (shot.kind == Attack.Normal && s.time > 30) s.time -= 30;
		}

		public override void AnyReaction(Player p, ArmState s, Reaction r, Element with, NPC target) {
			if (r != Reaction.Swirl) return;
			s.charges = (int)with;
			s.count[3] = Math.Min(4, s.count[3] + 1);
			s.clock[3] = 480;
			if (!C(p, 4)) return;
			s.clock[4] = 600;
			E(p).Favor(with, 0.2f, 600);
		}

		public override (int now, int max) Gauge(Player p, ArmState s) => (s.count[3], 4);
	}
}
