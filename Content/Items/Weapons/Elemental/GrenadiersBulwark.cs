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
	/// <summary>Lightning sword of a guards officer. The shield fires back.</summary>
	public class GrenadiersBulwark : ElementalArm
	{
		public override Element Element => Element.Lightning;
		public override Grip Grip => Grip.Sword;
		public override ArmStyle Style => ArmStyle.Guardian;
		protected override int Speed => 19;
		protected override float SkillCooldown => 12f;
		protected override float BurstCooldown => 16f;
		public override int Combo => 5;
		protected override int ChargedMana => 8;
		protected override float ChargedTime => 1.3f;

		public override int Stars => 4;

		public override Light Light => Light.Star;

		protected override bool FreeCharge(Player p, ArmState s) => s.stacks >= 40;

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			if (s.stacks < 40) {
				base.Charged(p, s, aim);
				return;
			}
			Vector2 at = Cursor(p, 30f);
			float mult = 1.5f + 0.02f * s.stacks;
			s.stacks = 0;
			Swing(p, aim, SwingMode.Thrust, 0.3f, Attack.Skill);
			Later(p, 14, () => {
				Blast(p, at, 6f, mult, Attack.Charged, Element, 7f);
				Sound(SoundID.Item14, at);
			});
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			p.velocity = aim * 17f;
			p.SetImmuneTimeForAllTypes(14);
			Swing(p, aim, SwingMode.Thrust, 1.6f, Attack.Skill, 16, 1.2f, Element, true);
			E(p).Shield(p.statLifeMax2 * 14 / 100, 600);
			s.stacks = Math.Min(100, s.stacks + 40);
			Sound(SoundID.Item74, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Blast(p, p.Center, 7f, 2.0f, Attack.Burst, Element, 4f);
			Vector2 at = Cursor(p, 40f);
			for (int i = 0; i < 5; i++) Later(p, 20 + i * 12, () => {
				Blast(p, at + Main.rand.NextVector2Circular(50f, 20f), 4f, 0.6f, Attack.Burst, Element, 3f);
				Sound(SoundID.Item14 with { Volume = 0.5f }, at);
			});
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			ArmState s = S(p);
			if (shot.element != Element || shot.kind == Attack.Charged || s.time > 0) return;
			s.time = 12;
			s.stacks = Math.Min(100, s.stacks + 4);
		}

		public override (int now, int max) Gauge(Player p, ArmState s) => (s.stacks, 100);
	}
}
