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
	/// <summary>Lightning halberd of a graveyard watchman: the lamp goes out, and something older lights up.</summary>
	public class LampkeepersHalberd : ElementalArm
	{
		public override Element Element => Element.Lightning;
		public override Grip Grip => Grip.Spear;
		public override ArmStyle Style => ArmStyle.Finisher;
		protected override int Speed => 19;
		protected override float SkillCooldown => 13f;
		protected override float BurstCooldown => 16f;
		protected override int ChargedMana => 10;

		public override Light Light => Light.Moon;

		protected override Element Infusion(Player p, ArmState s) => s.stance > 0 ? Element : Element.None;
		protected override bool SkillReady(Player p, ArmState s) => s.stance > 0 ? s.time <= 0 : s.skill <= 0;

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			Bolt(p, p.MountedCenter + aim * 20f, aim * 18f, 1.6f, Attack.Charged, Infusion(p, s), Look.Icicle, Fly.Straight, pierce: 4, strong: true);
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			if (s.stance <= 0) {
				s.skill = Cool(p, SkillCooldown);
				s.stance = 600;
				s.time = 30;
				Blast(p, p.Center, 5f, 1f, Attack.Skill, Element, 3f);
				Sound(SoundID.Item103, p.Center);
				return;
			}
			s.time = C(p, 1) ? 210 : 300;
			Vector2 at = Cursor(p, 30f);
			for (int i = 0; i < 5; i++) {
				int k = i;
				Later(p, k * 4, () => {
					ArmBolt b = Bolt(p, at + new Vector2((k - 2) * 34f - 60f * p.direction, -320f), new Vector2(3f * p.direction, 18f), 0.1f, Attack.Skill, Element, Look.Icicle, Fly.Straight, 3f, 0.5f, strong: k == 2);
					b.Projectile.tileCollide = false;
					b.Projectile.timeLeft = 20;
				});
			}
			Cut(ref s.burst, 4f);
			s.clock[3] = 360;
			if (C(p, 2)) s.clock[2] = 360;
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Vector2 at = p.Center + aim * 70f;
			if (s.clock[3] > 0) {
				s.clock[3] = 0;
				s.burst = Cool(p, 7f);
				Blast(p, at, 8f, 2.6f, Attack.Burst, Element, 5f);
				Sound(SoundID.Item122, at);
				return;
			}
			bool lit = s.time2 > 0;
			Blast(p, at, 8f, 1.2f, Attack.Burst, Element, 2f);
			for (int i = 0; i < (lit ? 4 : 2); i++) { int k = i; Later(p, 14 + k * 8, () => Blast(p, at, 8f, k < 2 ? 0.7f : 0.8f, Attack.Burst, Element, 1f)); }
			Later(p, lit ? 58 : 42, () => {
				Blast(p, at, 8f, 2.4f, Attack.Burst, Element, 7f);
				Sound(SoundID.Item122, at);
			});
		}

		public override void HoldArm(Player p, ArmState s) {
			ElementPlayer e = E(p);
			if (C(p, 4)) {
				e.mastery += 50f;
				Power4(p);
			}
			if (C(p, 6)) e.moonBoost += 0.35f;
		}

		static void Power4(Player p) => p.GetDamage(DamageClass.Generic) += 0.12f;

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			ArmState s = S(p);
			if (shot.kind == Attack.Burst && C(p, 6)) m.SourceDamage += 0.2f;
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			ArmState s = S(p);
			if (s.clock[2] <= 0) return;
			Weaken(target, Element, 420);
			if (shot.kind != Attack.Normal) return;
			s.clock[2] = 0;
			Arms.Blast(p, target.Center, 4f, shot, 0.8f, Element, Attack.Skill, 2f);
		}

		public override void AnyReaction(Player p, ArmState s, Reaction r, Element with, NPC target) {
			if (E(p).blessed) s.time2 = 480;
		}
	}
}
