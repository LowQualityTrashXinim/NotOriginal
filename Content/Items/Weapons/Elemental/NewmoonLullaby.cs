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
	/// <summary>Water tome sung with closed eyes: the tide follows, and the moon pulls at everything.</summary>
	public class NewmoonLullaby : ElementalArm
	{
		public override Element Element => Element.Water;
		public override Grip Grip => Grip.Tome;
		public override ArmStyle Style => ArmStyle.Caller;
		protected override int Speed => 22;
		protected override float SkillCooldown => 14f;
		protected override float BurstCooldown => 18f;
		public override int Combo => 3;
		protected override int ChargedMana => 12;
		protected override float ChargedTime => 1.4f;

		public override Light Light => Light.Moon;

		protected override bool FreeCharge(Player p, ArmState s) => E(p).dew > 0;

		protected override void Normal(Player p, ArmState s, Vector2 aim, int step) {
			Bolt(p, p.MountedCenter + aim * 16f, aim * 11f, step == Combo - 1 ? 1.3f : 1f, Attack.Normal, Element, Look.Splash, Fly.Homing);
		}

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			Vector2 at = Cursor(p, 40f);
			if (E(p).dew <= 0) {
				Later(p, 10, () => Blast(p, at, 5f, 1.7f, Attack.Charged, Element, 5f));
				return;
			}
			E(p).dew--;
			for (int i = 0; i < 3; i++) Later(p, 6 + i * 8, () => Blast(p, at, 5f, 0.75f, Attack.Charged, Element.Grass, 2f));
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			Blast(p, p.Center, 7f, 1.3f, Attack.Skill, Element, 3f);
			Summon<MoonRipple>(p, p.Center, Vector2.Zero, 0f, Attack.Skill);
			if (C(p, 1)) Gravity(p, s, p.Center, Element);
		}

		void Gravity(Player p, ArmState s, Vector2 at, Element element) {
			s.stacks = 0;
			Later(p, 8, () => Blast(p, at, 7f, C(p, 4) ? 3.4f : 2.4f, Attack.Skill, element, 0f));
			Pull(at, 10f, 9f);
			s.count[3] = Math.Min(3, s.count[3] + 1);
			s.clock[3] = 600;
			if (C(p, 1)) Mana(p, 15);
			if (C(p, 2)) E(p).Rally(0.15f, 8f);
			Sound(SoundID.Item29, at);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Blast(p, p.Center, 12f, 2.4f, Attack.Burst, Element, 3f);
			Summon<MoonDomain>(p, p.Center, Vector2.Zero, 0f, Attack.Burst);
			Sound(SoundID.Item84, p.Center);
		}

		public override void HoldArm(Player p, ArmState s) {
			p.GetCritChance(DamageClass.Generic) += 5f * s.count[3];
		}

		public override void AnyReaction(Player p, ArmState s, Reaction r, Element with, NPC target) {
			if (!E(p).blessed || Find<MoonRipple>(p) == null || ++s.stacks < (C(p, 2) ? 4 : 5)) return;
			Gravity(p, s, target.Center, r switch { Reaction.Bloom => Element.Grass, Reaction.Crystallize => Element.Stone, _ => Element.Lightning });
		}

		public override (int now, int max) Gauge(Player p, ArmState s) => (s.stacks, Find<MoonRipple>(p) == null ? 0 : C(p, 2) ? 4 : 5);
	}
}
