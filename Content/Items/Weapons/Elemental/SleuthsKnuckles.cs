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
	/// <summary>Wind gauntlets of a detective who solves it first and proves it with his fists.</summary>
	public class SleuthsKnuckles : ElementalArm
	{
		public override Element Element => Element.Wind;
		public override Grip Grip => Grip.Fists;
		public override ArmStyle Style => ArmStyle.Flurry;
		protected override int Speed => 13;
		protected override float SkillCooldown => 9f;
		protected override float BurstCooldown => 15f;
		public override int Combo => 5;
		protected override int ChargedMana => 8;
		protected override float ChargedTime => 1.3f;

		public override int Stars => 4;

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			Swing(p, aim, SwingMode.Up, 1.6f, Attack.Charged, reach: 1.2f);
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			float mult = 1.6f + 0.45f * s.count[2];
			s.count[2] = s.clock[2] = 0;
			Swing(p, aim, SwingMode.Thrust, 0.2f, Attack.Skill, 16, 1.2f);
			Blast(p, p.Center + aim * 40f, 4f, mult, Attack.Skill, Element, 8f);
			Sound(SoundID.Item74, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Vector2 at = p.Center + aim * 60f;
			Pull(at, 14f, 12f);
			int left = 4;
			foreach (NPC n in Near(at, 9f)) {
				Element e = ElementNPC.Of(n).aura;
				if (e is not (Element.Fire or Element.Water or Element.Ice or Element.Lightning) || left-- <= 0) continue;
				NPC target = n;
				Later(p, 24, () => { if (target.active) Blast(p, target.Center, 3f, 0.6f, Attack.Burst, e, 1f); });
			}
			Blast(p, at, 7f, 2.3f, Attack.Burst, Element, 0f);
			Sound(SoundID.Item66, p.Center);
		}

		static void Clue(ArmState s) {
			s.count[2] = Math.Min(4, s.count[2] + 1);
			s.clock[2] = 1200;
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			ArmState s = S(p);
			if (shot.kind != Attack.Normal || ++s.stacks < 5) return;
			s.stacks = 0;
			Clue(s);
		}

		public override void AnyReaction(Player p, ArmState s, Reaction r, Element with, NPC target) {
			if (r == Reaction.Swirl) Clue(s);
		}

		public override (int now, int max) Gauge(Player p, ArmState s) => (s.count[2], 4);
	}
}
