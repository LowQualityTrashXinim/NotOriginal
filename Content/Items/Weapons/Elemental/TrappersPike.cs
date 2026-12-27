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
	/// <summary>Lightning spear of a hunter from the far north, and of the hound that comes with him.</summary>
	public class TrappersPike : ElementalArm
	{
		public override Element Element => Element.Lightning;
		public override Grip Grip => Grip.Spear;
		public override ArmStyle Style => ArmStyle.Caller;
		protected override int Speed => 19;
		protected override float SkillCooldown => 10f;
		protected override float BurstCooldown => 16f;
		public override int Combo => 5;
		protected override int ChargedMana => 8;
		protected override float ChargedTime => 1.3f;

		public override int Stars => 4;

		public override Light Light => Light.Star;

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			Bolt(p, p.MountedCenter + aim * 20f, aim * 24f, 1.7f, Attack.Skill, Element, Look.Spike, Fly.Straight, pierce: 3, strong: true);
			Sound(SoundID.Item40, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Blast(p, p.Center + aim * 60f, 7f, 1.8f, Attack.Burst, Element, 4f);
			Summon<HuntingHound>(p, p.Center, Vector2.Zero, 0f, Attack.Burst);
			Sound(SoundID.Item122, p.Center);
		}

		public override void HoldArm(Player p, ArmState s) {
			if (Find<HuntingHound>(p) != null) E(p).starBoost += 0.2f;
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			ArmState s = S(p);
			if (shot.kind == Attack.Skill) Weaken(target, Element, 600);
		}
	}
}
