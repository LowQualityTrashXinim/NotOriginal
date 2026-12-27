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
	/// <summary>Wind bow of a peacemaker in the sky: rides the air and empties six chambers at once.</summary>
	public class HighridersBow : ElementalArm
	{
		public override Element Element => Element.Wind;
		public override Grip Grip => Grip.Bow;
		public override ArmStyle Style => ArmStyle.Barrage;
		protected override int Speed => 12;
		protected override float SkillCooldown => 8f;
		protected override float BurstCooldown => 16f;
		public override int Combo => 3;
		protected override float ChargedTime => 2.0f;

		protected override bool SkillReady(Player p, ArmState s) => s.skill <= 0 || s.stance > 0;

		protected override void Normal(Player p, ArmState s, Vector2 aim, int step) {
			if (s.stance <= 0) {
				base.Normal(p, s, aim, step);
				return;
			}
			if (step < Combo - 1) {
				for (int i = -1; i <= 1; i += 2) Shell(p, aim.RotatedBy(i * 0.25f), 0.55f, Element, Attack.Normal);
				return;
			}
			Element found = Found(p.Center, 34f, Element);
			int first = C(p, 1) ? 1 : 3;
			for (int i = 0; i < 6; i++) {
				int k = i;
				Later(p, 1 + k * 2, () => {
					ArmBolt b = Shell(p, aim.RotatedBy((k - 2.5f) * 0.18f), 0.5f, k >= first ? found : Element, Attack.Normal);
					if (k != first || !C(p, 2)) return;
					b.Projectile.ai[2] = 4f;
					b.burstMult = 1.2f;
				});
			}
			if (C(p, 6)) s.clock[6] = 180;
			Sound(SoundID.Item38, p.Center);
		}

		ArmBolt Shell(Player p, Vector2 dir, float mult, Element element, Attack kind) => Bolt(p, p.MountedCenter + dir * 18f, dir * 14f, mult, kind, element, Look.Spike, Fly.Homing);

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			Bolt(p, p.MountedCenter + aim * 20f, aim * 19f, 2f, Attack.Charged, Element, Look.Arrow, Fly.Straight, pierce: 2, strong: true);
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			if (s.stance > 0) {
				s.stance = 0;
				StanceEnd(p, s);
				return;
			}
			s.stance = 480;
			Blast(p, p.Center, 6f, 1.5f, Attack.Skill, Element, 6f);
			p.velocity.Y = -9f;
			Sound(SoundID.Item66, p.Center);
		}

		public override void StanceEnd(Player p, ArmState s) {
			s.skill = Cool(p, SkillCooldown);
			Alight(p);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Vector2 at = Cursor(p, 40f);
			Blast(p, at, 6f, 2f, Attack.Burst, Element, 5f);
			Element found = Found(at, 20f, Element);
			for (int i = 0; i < 6; i++) {
				int k = i;
				Later(p, 6 + k * 4, () => Shell(p, aim.RotatedByRandom(0.8f), 0.6f, k % 2 == 0 ? found : Element, Attack.Burst));
			}
			if (!C(p, 4)) return;
			Mana(p, 40);
			Later(p, 40, () => Blast(p, at, 6f, 1.6f, Attack.Burst, found, 4f));
		}

		public override void HoldArm(Player p, ArmState s) {
			if (s.stance > 0) Hover(p, 7f);
		}

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			ArmState s = S(p);
			if (s.clock[6] > 0) m.CritDamage += 0.4f;
		}
	}
}
