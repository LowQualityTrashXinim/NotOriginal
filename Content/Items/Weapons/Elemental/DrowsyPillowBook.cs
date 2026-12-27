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
	/// <summary>Wind tome of someone who treats bad dreams: drift through them, and leave something sweet.</summary>
	public class DrowsyPillowBook : ElementalArm
	{
		public override Element Element => Element.Wind;
		public override Grip Grip => Grip.Tome;
		public override ArmStyle Style => ArmStyle.Mender;
		protected override int Speed => 20;
		protected override float SkillCooldown => 14f;
		protected override float BurstCooldown => 17f;
		public override int Combo => 3;
		protected override int ChargedMana => 10;
		protected override float ChargedTime => 1.4f;

		protected override void Normal(Player p, ArmState s, Vector2 aim, int step) {
			Bolt(p, p.MountedCenter + aim * 16f, aim * 11f, step == Combo - 1 ? 1.3f : 1f, Attack.Normal, Element, Look.Crescent, Fly.Homing);
		}

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			Vector2 at = Cursor(p, 40f);
			Later(p, 10, () => Blast(p, at, 5f, 1.7f, Attack.Charged, Element, 5f));
		}

		protected override bool SkillReady(Player p, ArmState s) => s.skill <= 0 || s.stance > 0;

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			if (s.stance > 0) {
				s.stance = 0;
				StanceEnd(p, s);
				return;
			}
			s.skill = Cool(p, SkillCooldown);
			s.stance = 300;
			s.charges = 0;
			p.velocity.Y = -7f;
			Blast(p, p.Center, 6f, 1.2f, Attack.Skill, Element, 4f);
			Sound(SoundID.Item24, p.Center);
		}

		public override void StanceEnd(Player p, ArmState s) {
			Alight(p);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Pull(p.Center, 16f, 12f);
			Blast(p, p.Center, 8f, 2f, Attack.Burst, Element, 0f);
			Summon<DreamTapir>(p, p.Center, Vector2.Zero, 0f, Attack.Burst);
		}

		public override void HoldArm(Player p, ArmState s) {
			if (s.stance <= 0) return;
			ElementPlayer e = E(p);
			Hover(p, 5f);
			e.reaction[(int)Reaction.Swirl] += 0.3f + 0.001f * e.mastery + (C(p, 6) ? 0.5f : 0f);
			if (C(p, 2)) foreach (Element k in new[] { Element.Fire, Element.Water, Element.Ice, Element.Lightning }) e.element[(int)k] += Math.Min(0.3f, 0.001f * e.mastery);
			if (s.stance % 45 == 0 && Mine(p)) Blast(p, p.Center, 5f, 0.7f, Attack.Skill, Element, 1f);
		}

		public override void AnyReaction(Player p, ArmState s, Reaction r, Element with, NPC target) {
			if (r != Reaction.Swirl || s.stance <= 0) return;
			if (s.charges < 2) {
				s.charges++;
				s.stance += 150;
			}
			if (!C(p, 1) || s.clock[1] > 0) return;
			s.clock[1] = 180;
			Vector2 at = target.Center;
			Later(p, 6, () => Blast(p, at, 4f, 1.4f, Attack.Skill, Element, 1f));
		}
	}
}
