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
	/// <summary>Stone saber of a rider under the full moon: hoofbeats, then a charge nobody hears coming.</summary>
	public class WhiteSteedSaber : ElementalArm
	{
		public override Element Element => Element.Stone;
		public override Grip Grip => Grip.Sword;
		public override ArmStyle Style => ArmStyle.Duelist;
		protected override int Speed => 16;
		protected override float SkillCooldown => 15f;
		protected override float BurstCooldown => 16f;
		public override int Combo => 4;

		public override Light Light => Light.Moon;

		protected override Element Infusion(Player p, ArmState s) => s.stance > 0 ? Element : Element.None;
		protected override bool SkillReady(Player p, ArmState s) => s.stance > 0 ? s.charges >= 60 && s.count[0] < (C(p, 1) ? 5 : 4) : s.skill <= 0;

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			Swing(p, aim, SwingMode.Down, 0.9f, Attack.Charged, 12);
			Later(p, 12, () => { if (p.HeldItem.type == Type) Swing(p, aim, SwingMode.Up, 0.9f, Attack.Charged, 12); });
		}
		protected override void Normal(Player p, ArmState s, Vector2 aim, int step) {
			base.Normal(p, s, aim, step);
			if (s.stance <= 0 || step != Combo - 1) return;
			float mult = s.clock[4] > 0 ? 2.2f : 0.9f;
			s.clock[4] = 0;
			Later(p, 10, () => Blast(p, p.MountedCenter + aim * 50f, 4f, mult, Attack.Skill, Element, 3f));
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			if (s.stance <= 0) {
				s.skill = Cool(p, SkillCooldown);
				s.stance = 720;
				s.count[0] = 0;
				s.charges = C(p, 1) ? 100 : 0;
				Blast(p, p.Center, 5f, 1.2f, Attack.Skill, Element, 3f);
				Sound(SoundID.Item29, p.Center);
				return;
			}
			int spent = C(p, 6) ? s.charges : 60;
			float more = (C(p, 6) ? 1f + 0.015f * (spent - 60) : 1f) * (C(p, 1) && s.count[0] == 0 ? 1.5f : 1f);
			s.charges -= spent;
			s.count[0]++;
			p.velocity = aim * 20f;
			p.SetImmuneTimeForAllTypes(18);
			Swing(p, aim, SwingMode.Thrust, 1.6f, Attack.Skill, 16, 1.3f, Element, true);
			Later(p, 14, () => {
				Blast(p, p.Center, 6f, 2.2f * more, Attack.Burst, Element, 6f);
				Sound(SoundID.Item89, p.Center);
			});
			if (C(p, 4)) s.clock[4] = 480;
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Vector2 at = p.Center + aim * 50f;
			Blast(p, at, 9f, 1.6f, Attack.Burst, Element, 3f);
			Later(p, 16, () => Blast(p, at, 9f, 2.8f, Attack.Burst, Element, 7f));
			if (s.stance > 0) s.stance += 120;
			Sound(SoundID.Item88, at);
		}

		public override void HoldArm(Player p, ArmState s) {
			if (C(p, 2) && s.stance > 0) E(p).moonBoost += 0.3f;
		}

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			ArmState s = S(p);
			if (shot.kind == Attack.Burst) m.SourceDamage.Flat += p.statDefense * (C(p, 2) ? 2f : 1f);
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			ArmState s = S(p);
			if (s.stance <= 0 || s.time > 0 || shot.kind is not (Attack.Normal or Attack.Charged)) return;
			s.time = 8;
			s.charges = Math.Min(100, s.charges + (C(p, 6) ? 15 : 10));
		}

		public override (int now, int max) Gauge(Player p, ArmState s) => (s.charges, s.stance > 0 ? 100 : 0);
	}
}
