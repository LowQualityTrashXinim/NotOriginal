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
	/// <summary>Lightning greatsword of a head maid: an anchor, a storm, and not one speck left behind.</summary>
	public class PalaceAnchor : ElementalArm
	{
		public override Element Element => Element.Lightning;
		public override Grip Grip => Grip.Greatsword;
		public override ArmStyle Style => ArmStyle.Guardian;
		protected override int Speed => 31;
		protected override float SkillCooldown => 15f;
		protected override float BurstCooldown => 17f;
		public override int Combo => 4;
		protected override int ChargedMana => 12;
		protected override float ChargedTime => 1.2f;

		public override Light Light => Light.Star;

		protected override Element Infusion(Player p, ArmState s) => s.time2 > 0 ? Element : Element.None;

		protected override float Pace(Player p, ArmState s) => s.stance > 0 ? 1.2f : 1f;

		protected override bool SkillReady(Player p, ArmState s) => s.skill <= 0 || s.stacks >= 10 && s.time2 > 0;

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			Swing(p, aim, SwingMode.Spin, 1.5f, Attack.Charged, 36);
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			if (s.stacks >= 10 && s.time2 > 0) {
				s.stacks = 0;
				if (C(p, 1)) Mana(p, 40);
				if (down || C(p, 4)) E(p).Shield(p.statLifeMax2 / 5, 720);
				if (down) {
					E(p).Rally(C(p, 1) ? 0.22f : 0.15f, 15f);
					Sound(SoundID.Item29, p.Center);
					return;
				}
				s.stance = 480;
				Blast(p, p.Center + aim * 60f, 8f, C(p, 2) ? 4.4f : 3.2f, Attack.Skill, Element, 8f);
				Sound(SoundID.Item122, p.Center);
				return;
			}
			s.skill = Cool(p, SkillCooldown);
			s.time2 = 1200;
			s.stacks = Math.Max(s.stacks, C(p, 2) ? 6 : 0);
			Blast(p, p.Center, 6f, 1.4f, Attack.Skill, Element, 5f);
			Summon<StormAnchor>(p, p.Center, Vector2.Zero, 0f, Attack.Skill);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			for (int i = 0; i < 5; i++) Later(p, 2 + i * 8, () => Blast(p, p.Center, 9f, 0.75f, Attack.Burst, Element, 2f));
			E(p).Rally(0.12f, 12f);
			Sound(SoundID.Item92, p.Center);
		}

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			ArmState s = S(p);
			if (!C(p, 6) || shot.kind != Attack.Skill) return;
			if (Main.rand.NextBool(10)) m.SetCrit();
			m.CritDamage += 0.5f;
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			ArmState s = S(p);
			if (s.time2 > 0 && shot.kind is Attack.Normal or Attack.Charged) s.stacks = Math.Min(10, s.stacks + 1);
		}

		public override (int now, int max) Gauge(Player p, ArmState s) => (s.stacks, s.time2 > 0 ? 10 : 0);
	}
}
