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
	/// <summary>Fire tome of a legal adviser. Every clause burns.</summary>
	public class LetterOfTheLaw : ElementalArm
	{
		public override Element Element => Element.Fire;
		public override Grip Grip => Grip.Tome;
		public override ArmStyle Style => ArmStyle.Charger;
		protected override int Speed => 24;
		protected override float SkillCooldown => 9f;
		protected override float BurstCooldown => 16f;
		public override int Combo => 3;
		protected override int ChargedMana => 10;
		protected override float ChargedTime => 1.4f;

		public override int Stars => 4;

		protected override void Normal(Player p, ArmState s, Vector2 aim, int step) {
			Bolt(p, p.MountedCenter + aim * 16f, aim * 11f, step == Combo - 1 ? 1.3f : 1f, Attack.Normal, Element, Look.Splash, Fly.Homing);
		}

		protected override bool FreeCharge(Player p, ArmState s) => s.count[2] >= 3;

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			Vector2 at = Cursor(p, 40f);
			float mult = 1.8f * (1f + 0.35f * s.count[2]);
			s.count[2] = s.clock[2] = 0;
			Later(p, 10, () => Blast(p, at, 5f, mult, Attack.Charged, Element, 5f));
		}

		static void Seal(ArmState s, int n) {
			s.count[2] = Math.Min(3, s.count[2] + n);
			s.clock[2] = 600;
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			Seal(s, 3);
			Vector2 at = Cursor(p, 40f);
			Blast(p, at, 5f, 1.7f, Attack.Skill, Element, 4f);
			Sound(SoundID.Item74, at);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Blast(p, p.Center, 7f, 2.2f, Attack.Burst, Element, 4f);
			s.stance = 720;
			Sound(SoundID.Item74, p.Center);
		}

		public override void HoldArm(Player p, ArmState s) {
			if (s.stance > 0 && s.stance % 60 == 0) Seal(s, 1);
		}

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			ArmState s = S(p);
			if (s.stance > 0 && shot.kind == Attack.Charged) m.SourceDamage += 0.35f;
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			ArmState s = S(p);
			if (shot.kind == Attack.Normal) Seal(s, 1);
		}

		public override (int now, int max) Gauge(Player p, ArmState s) => (s.count[2], 3);
	}
}
