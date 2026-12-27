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
	/// <summary>Fire greatsword that gathers the spirit of a whole fight, and lets it fall like the sun at noon.</summary>
	public class NoonfallGreatsword : ElementalArm
	{
		public override Element Element => Element.Fire;
		public override Grip Grip => Grip.Greatsword;
		public override ArmStyle Style => ArmStyle.Crusher;
		protected override int Speed => 32;
		protected override float SkillCooldown => 14f;
		protected override float BurstCooldown => 18f;
		public override int Combo => 4;
		protected override int ChargedMana => 12;
		protected override float ChargedTime => 1.3f;

		protected override Element Infusion(Player p, ArmState s) => s.stance > 0 ? Element : Element.None;
		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			Swing(p, aim, SwingMode.Spin, 1.5f, Attack.Charged, 36);
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			Blast(p, p.Center, 6f, 1.2f, Attack.Skill, Element, 5f);
			if (down) s.stance = 480;
			else Summon<SunRing>(p, p.Center, Vector2.Zero, 0f, Attack.Skill);
			Sound(SoundID.Item74, p.Center);
		}

		void Spirit(Player p, ArmState s, int n) => s.charges = Math.Min(100, s.charges + (C(p, 1) ? n * 5 / 4 : n));

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			float mult = 2.4f + 0.024f * s.charges;
			s.charges = 0;
			s.stance = Math.Max(s.stance, 420);
			p.velocity.Y = -10f;
			p.SetImmuneTimeForAllTypes(30);
			Later(p, 14, () => {
				Blast(p, p.Center + aim * 50f, 10f, mult, Attack.Burst, Element, 10f);
				Sound(SoundID.Item74, p.Center);
			});
			if (C(p, 4)) E(p).Rally(0.2f, 10f);
		}

		public override void HoldArm(Player p, ArmState s) {
			if (s.stance <= 0) return;
			p.moveSpeed += 0.7f;
			p.maxRunSpeed += 4f;
			p.accRunSpeed += 4f;
		}

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			ArmState s = S(p);
			if (s.stance > 0 && shot.kind is Attack.Normal or Attack.Charged or Attack.Plunge) m.SourceDamage += 0.3f;
			if (C(p, 1) && s.charges >= 100) m.SourceDamage += 0.15f;
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			ArmState s = S(p);
			if (s.time > 0) return;
			s.time = 9;
			Spirit(p, s, 4);
		}

		public override void AnyReaction(Player p, ArmState s, Reaction r, Element with, NPC target) {
			Spirit(p, s, 5);
		}

		public override (int now, int max) Gauge(Player p, ArmState s) => (s.charges, 100);
	}
}
