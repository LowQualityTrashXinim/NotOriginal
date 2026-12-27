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
	/// <summary>Ice lance of a man who smiles while he works, and signs every piece.</summary>
	public class EngraversLance : ElementalArm
	{
		public override Element Element => Element.Ice;
		public override Grip Grip => Grip.Spear;
		public override ArmStyle Style => ArmStyle.Duelist;
		protected override int Speed => 18;
		protected override float SkillCooldown => 14f;
		protected override float BurstCooldown => 16f;
		protected override int ChargedMana => 10;

		protected override Element Infusion(Player p, ArmState s) => s.stance > 0 ? Element : Element.None;
		protected override bool SkillReady(Player p, ArmState s) => s.stance > 0 ? s.stacks >= 4 && s.count[0] < (C(p, 6) ? 5 : 3) : s.skill <= 0;

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			p.velocity = aim * 10f;
			Swing(p, aim, SwingMode.Thrust, 1.5f, Attack.Charged, reach: 1.15f);
		}

		void Will(Player p, ArmState s, int n) => s.charges = Math.Min(100, s.charges + (C(p, 1) ? n * 2 : n));

		public override void SwitchedIn(Player p, ArmState s, float away) => Will(p, s, (int)Math.Min(100f, away * 6f));

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			if (s.stance <= 0) {
				s.skill = Cool(p, SkillCooldown);
				s.stance = 600;
				s.stacks = s.count[0] = 0;
				Blast(p, p.Center, 5f, 1f, Attack.Skill, Element, 3f);
				if (C(p, 4)) Mana(p, 40);
				Sound(SoundID.Item30, p.Center);
				return;
			}
			s.stacks = 0;
			s.count[0]++;
			float mult = 2.5f + 0.01f * s.charges;
			if (!C(p, 6)) s.charges = Math.Max(0, s.charges - 40);
			p.velocity = aim * 9f;
			Swing(p, aim, SwingMode.Thrust, 0.5f, Attack.Skill, 14, 1.2f);
			Later(p, 6, () => Blast(p, p.MountedCenter + aim * 70f, 6f, mult, Attack.Skill, Element, 6f));
			if (C(p, 2)) Sign(p, s);
			Sound(SoundID.Item71, p.Center);
		}

		/// <summary>The second constellation: the next hit cuts deeper, and your Mastery rises.</summary>
		static void Sign(Player p, ArmState s) {
			s.clock[2] = 240;
			E(p).Inspire(80f, 8f);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			float mult = 3.2f + 0.016f * (C(p, 4) && s.stance > 0 ? 100 : s.charges);
			s.charges = 0;
			for (int i = 0; i < 4; i++) Later(p, 4 + i * 6, () => Blast(p, p.MountedCenter + aim * 70f, 9f, mult / 4f, Attack.Burst, Element, 2f));
			if (s.stance > 0) s.stance += 90;
			if (C(p, 2)) Sign(p, s);
		}

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			ArmState s = S(p);
			if (C(p, 6) && shot.kind is Attack.Skill or Attack.Burst) m.CritDamage += 0.5f;
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			ArmState s = S(p);
			if (s.stance <= 0 || shot.kind is not (Attack.Normal or Attack.Charged)) return;
			if (s.clock[2] > 0) {
				s.clock[2] = 0;
				Arms.Blast(p, target.Center, 5f, shot, 1.5f, Element, Attack.Skill, 3f);
			}
			if (s.time > 0) return;
			s.time = 8;
			s.stacks = Math.Min(4, s.stacks + 1);
		}

		public override void AnyReaction(Player p, ArmState s, Reaction r, Element with, NPC target) {
			Will(p, s, 12);
		}

		public override (int now, int max) Gauge(Player p, ArmState s) => (s.charges, 100);
	}
}
