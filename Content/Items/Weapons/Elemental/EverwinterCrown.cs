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
	/// <summary>Ice bow of a queen of winter: loves from a distance, or fights with honor up close.</summary>
	public class EverwinterCrown : ElementalArm
	{
		public override Element Element => Element.Ice;
		public override Grip Grip => Grip.Bow;
		public override ArmStyle Style => ArmStyle.Finisher;
		protected override int Speed => 18;
		protected override float SkillCooldown => 15f;
		protected override float BurstCooldown => 18f;
		public override int Combo => 5;
		protected override float ChargedTime => 2.0f;

		public override Light Light => Light.Star;

		protected override void Normal(Player p, ArmState s, Vector2 aim, int step) {
			if (s.stance <= 0) {
				base.Normal(p, s, aim, step);
				return;
			}
			bool last = step == Combo - 1;
			ArmBolt b = Bolt(p, p.MountedCenter + aim * 20f, aim * 20f, last ? 0.6f : 1.15f, Attack.Normal, Element, Look.Icicle, Fly.Straight, last ? 5f : 0f, 1.8f, pierce: last ? 1 : 4, strong: last);
			b.Projectile.scale = last ? 2f : 1.5f;
		}

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			Bolt(p, p.MountedCenter + aim * 20f, aim * 19f, 2.1f, Attack.Charged, Element, Look.Arrow, Fly.Straight, pierce: 2, strong: true);
		}

		protected override bool SkillReady(Player p, ArmState s) => s.skill <= 0 || s.clock[6] > 0 && s.stance > 0;

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			if (s.stance > 0 && s.clock[6] > 0) {
				s.clock[6] = 0;
				Blast(p, p.Center + aim * 90f, 8f, 2.5f, Attack.Skill, Element, 6f);
				return;
			}
			s.skill = Cool(p, SkillCooldown);
			s.time = 1200;
			Blast(p, p.Center, 6f, 1f, Attack.Skill, Element, 3f);
			if (down) s.stance = 600;
			else Summon<PaleCrown>(p, p.Center, Vector2.Zero, 0f, Attack.Skill);
			if (C(p, 6)) s.clock[6] = 1800;
			Sound(SoundID.Item28, p.Center);
		}

		public override void SwitchedOut(Player p, ArmState s) {
			if (s.stance > 0 || s.clock[6] <= 0 || Find<PaleCrown>(p) == null) return;
			s.clock[6] = 0;
			Blast(p, p.Center, 11f, 2f, Attack.Skill, Element, 4f);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			if (s.stance > 0) {
				Blast(p, p.Center + aim * 80f, 9f, 4.2f, Attack.Burst, Element, 8f);
				s.stance += 180;
			}
			else {
				Blast(p, p.Center, 11f, 2.6f, Attack.Burst, Element, 4f);
				Summon<PaleCrown>(p, p.Center, Vector2.Zero, 0f, Attack.Skill).blessed = true;
			}
			Sound(SoundID.Item120, p.Center);
		}

		public override void HoldArm(Player p, ArmState s) {
			if (s.time > 0 && C(p, 1)) E(p).element[(int)Element] += C(p, 4) ? 0.16f : 0.12f;
		}

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			ArmState s = S(p);
			if (s.time > 0) m.CritDamage += C(p, 4) ? 0.3f : 0.15f;
			if (C(p, 2) && s.stance > 0 && shot.kind is Attack.Normal or Attack.Burst) m.SourceDamage += 0.25f;
		}

		public override (int now, int max) Gauge(Player p, ArmState s) => (s.clock[6] > 0 ? 1 : 0, C(p, 6) ? 1 : 0);
	}
}
