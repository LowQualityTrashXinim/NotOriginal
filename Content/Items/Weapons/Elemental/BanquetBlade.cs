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
	/// <summary>Wind sword of a commander at a winter feast: every toast is sharper than the last.</summary>
	public class BanquetBlade : ElementalArm
	{
		public override Element Element => Element.Wind;
		public override Grip Grip => Grip.Sword;
		public override ArmStyle Style => ArmStyle.Flurry;
		protected override int Speed => 14;
		protected override float SkillCooldown => 15f;
		protected override float BurstCooldown => 16f;
		public override int Combo => 6;

		public override Light Light => Light.Star;

		protected override Element Infusion(Player p, ArmState s) => s.stance > 0 ? Element : Element.None;
		protected override bool SkillReady(Player p, ArmState s) => s.stance > 0 ? s.time <= 0 && (s.charges >= 2 || C(p, 1) && s.count[1] == 0) : s.skill <= 0;

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			p.velocity = aim * 13f;
			p.SetImmuneTimeForAllTypes(8);
			Swing(p, aim, SwingMode.Down, 1.4f, Attack.Charged, reach: 1.15f);
		}

		ArmBolt Blade(Player p, Vector2 dir, float mult) {
			ArmBolt b = Bolt(p, p.MountedCenter - Vector2.UnitY * 20f, dir * 13f, mult * (1f + 0.1f * S(p).count[3]), Attack.Burst, Element, Look.Crescent, Fly.Homing, pierce: 3, strong: true);
			b.Projectile.scale = 1.6f;
			b.Projectile.tileCollide = false;
			return b;
		}

		void Discipline(ArmState s, int n) {
			s.count[3] = Math.Min(6, s.count[3] + n);
			s.clock[3] = 1200;
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			if (s.stance <= 0) {
				s.skill = Cool(p, SkillCooldown);
				s.stance = 720;
				s.charges = 2;
				s.stacks = s.count[0] = s.count[1] = 0;
				if (C(p, 2)) Discipline(s, 6);
				Blast(p, p.Center, 6f, 1.3f, Attack.Skill, Element, 4f);
				Sound(SoundID.Item66, p.Center);
				return;
			}
			s.time = 24;
			if (C(p, 1) && s.count[1] == 0) s.count[1] = 1;
			else s.charges -= 2;
			int level = Math.Min(3, ++s.stacks);
			p.velocity = aim * 13f;
			p.SetImmuneTimeForAllTypes(12);
			Swing(p, aim, SwingMode.Thrust, 0.4f, Attack.Skill, 12, 1.2f);
			Later(p, 6, () => Blast(p, p.Center + aim * 30f, 6f, level switch { 1 => 1.3f, 2 => 1.9f, _ => 2.7f }, Attack.Skill, Element, 4f));
			if (level >= 2) Blade(p, aim, 1f);
			Discipline(s, 1);
			if (level == 3 && C(p, 6)) s.clock[6] = 300;
			if (s.stacks >= (C(p, 1) ? 6 : 5)) s.stance = 1;
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			for (int i = 0; i < 5; i++) { int k = i; Later(p, k * 5, () => Blade(p, aim.RotatedBy((k - 2) * 0.4f), 0.75f)); }
			s.charges = Math.Min(6, s.charges + 1);
			Discipline(s, 1);
			Sound(SoundID.Item71, p.Center);
		}

		public override void HoldArm(Player p, ArmState s) {
			if (C(p, 1) && s.stance > 0) E(p).starBoost += 0.2f;
			if (C(p, 2) && s.count[3] >= 6) p.GetDamage(DamageClass.Generic) += 0.18f;
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			ArmState s = S(p);
			if (s.stance <= 0 || shot.kind is not (Attack.Normal or Attack.Charged)) return;
			if (s.clock[6] > 0 && s.time2 <= 0) {
				s.time2 = 40;
				Blade(p, Aim(p), 0.7f);
			}
			if (++s.count[0] < 4) return;
			s.count[0] = 0;
			s.charges = Math.Min(6, s.charges + 1);
		}

		public override void AnyReaction(Player p, ArmState s, Reaction r, Element with, NPC target) {
			if (C(p, 4) && E(p).blessed) { E(p).Inspire(80f, 8f); E(p).Rally(0.15f, 8f); }
		}

		public override (int now, int max) Gauge(Player p, ArmState s) => (s.charges, s.stance > 0 ? 6 : 0);
	}
}
