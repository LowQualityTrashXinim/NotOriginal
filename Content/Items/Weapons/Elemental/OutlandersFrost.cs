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
	/// <summary>Ice sword of someone who has walked a very long way, to ask one last question in the snow.</summary>
	public class OutlandersFrost : ElementalArm
	{
		public override Element Element => Element.Ice;
		public override Grip Grip => Grip.Sword;
		public override ArmStyle Style => ArmStyle.Finisher;
		protected override int Speed => 17;
		protected override float SkillCooldown => 14f;
		protected override float BurstCooldown => 17f;

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			Swing(p, aim, SwingMode.Down, 0.9f, Attack.Charged, 12);
			Later(p, 12, () => { if (p.HeldItem.type == Type) Swing(p, aim, SwingMode.Up, 0.9f, Attack.Charged, 12); });
		}
		public override Light Light => Light.Star;

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			Blast(p, p.Center + aim * 60f, 5f, 1.5f, Attack.Skill, Element, 4f);
			Summon<FrostStar>(p, p.Center, Vector2.Zero, 0f, Attack.Skill);
			Sound(SoundID.Item30, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			float mult = 2.4f + 0.3f * s.stacks;
			if (C(p, 6)) {
				s.count[6] = s.stacks;
				s.clock[6] = 900;
			}
			if (C(p, 4)) Later(p, 18, () => Blast(p, p.Center + aim * 80f, 8f, 1.2f, Attack.Burst, Element, 2f));
			s.stacks = 0;
			Swing(p, aim, SwingMode.Thrust, 0.3f, Attack.Skill, 16, 1.3f);
			Later(p, 6, () => {
				Blast(p, p.Center + aim * 80f, 8f, mult, Attack.Burst, Element, 8f);
				Sound(SoundID.Item120, p.Center);
			});
		}

		public override void HoldArm(Player p, ArmState s) {
			E(p).starBoost += 0.05f * s.count[6];
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			ArmState s = S(p);
			if (shot.kind != Attack.Charged || s.time > 0 || !ElementNPC.Of(target).Has(Element.Ice)) return;
			s.time = 20;
			s.stacks = Math.Min(8, s.stacks + 1);
		}

		public override void AnyReaction(Player p, ArmState s, Reaction r, Element with, NPC target) {
			if (!C(p, 1) || !E(p).blessed || s.clock[1] > 0) return;
			s.clock[1] = 30;
			Mana(p, 10);
		}

		public override (int now, int max) Gauge(Player p, ArmState s) => (s.stacks, 8);
	}
}
