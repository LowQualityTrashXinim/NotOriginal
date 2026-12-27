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
	/// <summary>Lightning greatsword of a boy raised by wolves. He swings it like one.</summary>
	public class PackClaw : ElementalArm
	{
		public override Element Element => Element.Lightning;
		public override Grip Grip => Grip.Greatsword;
		public override ArmStyle Style => ArmStyle.Flurry;
		protected override int Speed => 24;
		protected override float SkillCooldown => 7f;
		protected override float BurstCooldown => 16f;
		public override int Combo => 4;
		protected override int ChargedMana => 12;
		protected override float ChargedTime => 1.3f;

		public override int Stars => 4;

		protected override float Pace(Player p, ArmState s) => s.stance > 0 ? 1.3f : 1f;

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			Blast(p, p.Center + aim * 50f, 5f, 1.8f, Attack.Skill, Element, 6f);
			s.count[2] = Math.Min(3, s.count[2] + 1);
			s.clock[2] = 1080;
			Sound(SoundID.Item122, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			float mult = 2.2f + 0.4f * s.count[2];
			s.count[2] = s.clock[2] = 0;
			Blast(p, p.Center, 7f, mult, Attack.Burst, Element, 6f);
			s.stance = 720;
			Sound(SoundID.Roar with { Volume = 0.5f, Pitch = 0.3f }, p.Center);
		}

		public override void HoldArm(Player p, ArmState s) {
			p.manaRegenBonus += 12 * s.count[2];
			if (s.stance > 0) p.statDefense += 8;
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			ArmState s = S(p);
			if (s.stance <= 0 || shot.kind != Attack.Normal || s.time > 0) return;
			s.time = 8;
			Arms.Blast(p, target.Center, 2f, shot, 0.35f, Element, Attack.Burst, 1f);
		}

		public override (int now, int max) Gauge(Player p, ArmState s) => (s.count[2], 3);
	}
}
