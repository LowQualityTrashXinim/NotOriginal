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
	/// <summary>Lightning tome of a scientist who keeps no rules: build it up, write it down, blow it up.</summary>
	public class GradientTheorem : ElementalArm
	{
		public override Element Element => Element.Lightning;
		public override Grip Grip => Grip.Tome;
		public override ArmStyle Style => ArmStyle.Charger;
		protected override int Speed => 24;
		protected override float SkillCooldown => 15f;
		protected override float BurstCooldown => 16f;
		public override int Combo => 3;
		protected override int ChargedMana => 14;
		protected override float ChargedTime => 1.4f;

		public override Light Light => Light.Star;

		protected override bool FreeCharge(Player p, ArmState s) => s.stacks > 0 && Find<ProbeCore>(p) is { over: true };

		protected override bool SkillReady(Player p, ArmState s) => s.skill <= 0 || s.time <= 0 && Find<ProbeCore>(p) != null;

		protected override void Normal(Player p, ArmState s, Vector2 aim, int step) {
			Bolt(p, p.MountedCenter + aim * 16f, aim * 12f, step == Combo - 1 ? 1.3f : 1f, Attack.Normal, Element, Look.Splash, Fly.Homing);
		}

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			Vector2 at = Cursor(p, 45f);
			if (s.stacks <= 0 || Find<ProbeCore>(p) is not { over: true }) {
				Later(p, 10, () => Blast(p, at, 5f, 1.8f, Attack.Charged, Element, 4f));
				return;
			}
			int beacons = s.stacks, back = 0;
			for (int i = 0; i < beacons; i++) {
				Later(p, 4 + i * 6, () => {
					Blast(p, at + Main.rand.NextVector2Circular(24f, 24f), 5f, 1.3f, Attack.Charged, Element, 2f);
					Sound(SoundID.Item94 with { Volume = 0.5f }, at);
				});
				if (C(p, 6) && Main.rand.NextFloat() < 0.34f) back++;
			}
			s.stacks = back;
			s.charges += beacons;
			if (!C(p, 4) || s.charges < 5) return;
			s.charges -= 5;
			Later(p, 40, () => Blast(p, at, 7f, 3f, Attack.Charged, Element, 6f));
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			if (s.time <= 0 && Find<ProbeCore>(p) is { } core) {
				s.time = 90;
				core.over = !core.over;
				Sound(core.over ? SoundID.Item93 : SoundID.Item29, core.Projectile.Center);
				return;
			}
			s.skill = Cool(p, SkillCooldown);
			s.time = 20;
			Vector2 at = Cursor(p, 32f);
			Blast(p, at, 6f, 1.2f, Attack.Skill, Element, 3f);
			Summon<ProbeCore>(p, at, Vector2.Zero, 0f, Attack.Skill).Beacon(C(p, 1) ? 1 : 0);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Blast(p, Cursor(p, 40f), 8f, 2.4f, Attack.Burst, Element, 4f);
			int max = C(p, 1) ? 5 : 3;
			s.count[3] = Math.Min(4, s.count[3] + max - s.stacks);
			s.clock[3] = 900;
			s.stacks = max;
			Sound(SoundID.Item122, p.Center);
		}

		public override void HoldArm(Player p, ArmState s) {
			p.GetCritChance(DamageClass.Generic) += 5f * s.count[3];
			if (C(p, 6)) E(p).starBoost += 0.2f;
		}

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			ArmState s = S(p);
			if (C(p, 1) && Find<ProbeCore>(p) != null) m.CritDamage += 0.3f;
		}

		public override void AnyReaction(Player p, ArmState s, Reaction r, Element with, NPC target) {
			if (E(p).blessed) Find<ProbeCore>(p)?.Beacon(1);
		}

		public override (int now, int max) Gauge(Player p, ArmState s) => (s.stacks, C(p, 1) ? 5 : 3);
	}
}
