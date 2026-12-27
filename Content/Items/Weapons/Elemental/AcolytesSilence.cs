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
	/// <summary>Lightning bow of the leader of a temple that officially isn't there.</summary>
	public class AcolytesSilence : ElementalArm
	{
		public override Element Element => Element.Lightning;
		public override Grip Grip => Grip.Bow;
		public override ArmStyle Style => ArmStyle.Sniper;
		protected override int Speed => 23;
		protected override float SkillCooldown => 8f;
		protected override float BurstCooldown => 15f;
		public override int Combo => 4;
		protected override int ChargedMana => 8;
		protected override float ChargedTime => 2.0f;

		public override int Stars => 4;

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			if (p.statMana < 60 || !p.CheckMana(25, true)) {
				base.Charged(p, s, aim);
				return;
			}
			ArmBolt b = Bolt(p, p.MountedCenter + aim * 20f, aim * 30f, 3.8f, Attack.Charged, Element, Look.Spike, Fly.Straight, pierce: -1, strong: true);
			b.Projectile.scale = 2f;
			b.Projectile.extraUpdates = 2;
			Sound(SoundID.Item122, p.Center);
		}

		protected override void Normal(Player p, ArmState s, Vector2 aim, int step) {
			if (s.stance <= 0) base.Normal(p, s, aim, step);
			else Bolt(p, p.MountedCenter + aim * 20f, aim * 20f, 1.3f, Attack.Burst, Element, Look.Spike, Fly.Straight, pierce: 2);
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			Blast(p, p.Center, 5f, 1.3f, Attack.Skill, Element, 5f);
			if (Near(p.Center, 5f).Count > 0) Mana(p, 15);
			p.velocity = new Vector2(-Math.Sign(aim.X) * 12f, -5f);
			p.SetImmuneTimeForAllTypes(12);
			Sound(SoundID.Item93, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			s.stance = 480;
			Sound(SoundID.Item29, p.Center);
		}

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			ArmState s = S(p);
			if (shot.kind == Attack.Burst) m.SourceDamage += 0.001f * E(p).mastery;
		}
	}
}
