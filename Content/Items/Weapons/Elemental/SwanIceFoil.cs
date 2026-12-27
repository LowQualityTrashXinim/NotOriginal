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
	/// <summary>Ice foil of a dancer: a double on the ice beside her, and a last turn that holds the whole house still.</summary>
	public class SwanIceFoil : ElementalArm
	{
		public override Element Element => Element.Ice;
		public override Grip Grip => Grip.Sword;
		public override ArmStyle Style => ArmStyle.Caller;
		protected override int Speed => 17;
		protected override float SkillCooldown => 14f;
		protected override float BurstCooldown => 17f;

		public override Light Light => Light.Star;

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			Swing(p, aim, SwingMode.Spin, 1.4f, Attack.Charged);
		}

		protected override bool SkillReady(Player p, ArmState s) => s.skill <= 0 || s.time > 0;

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			if (s.time > 0) {
				s.time = 0;
				for (int i = 0; i < 4; i++) Later(p, i * 8, () => Blast(p, p.Center, 7f, 0.5f, Attack.Skill, Element, 1f));
				Later(p, 36, () => {
					Blast(p, p.Center, 7f, C(p, 1) ? 3.5f : 2f, Attack.Skill, Element, 6f);
					Sound(SoundID.Item30, p.Center);
				});
				return;
			}
			s.skill = Cool(p, SkillCooldown);
			s.time = 360;
			Blast(p, p.Center, 6f, 1.3f, Attack.Skill, Element, 3f);
			Summon<SwanDouble>(p, p.Center, Vector2.Zero, 0f, Attack.Skill);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			for (int i = 0; i < 4; i++) Later(p, 2 + i * 9, () => Blast(p, p.Center, 9f, 0.7f, Attack.Burst, Element, 2f));
			Summon<SwanDouble>(p, p.Center, Vector2.Zero, 0f, Attack.Skill);
			s.time = 360;
			Sound(SoundID.Item29, p.Center);
		}

		public override void AnyReaction(Player p, ArmState s, Reaction r, Element with, NPC target) {
			if (!C(p, 4) || !E(p).blessed || s.clock[4] > 0) return;
			s.clock[4] = 210;
			Blast(p, target.Center, 5f, 1.2f, Attack.Skill, Element, 2f);
		}

		public override (int now, int max) Gauge(Player p, ArmState s) => (s.time > 0 ? 1 : 0, 1);
	}
}
