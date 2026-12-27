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
	/// <summary>Ice spear with a crossbow in the shaft, for a mapmaker who apologizes to the terrain.</summary>
	public class SurveyorsCrossbolt : ElementalArm
	{
		public override Element Element => Element.Ice;
		public override Grip Grip => Grip.Spear;
		public override ArmStyle Style => ArmStyle.Mender;
		protected override int Speed => 18;
		protected override float SkillCooldown => 12f;
		protected override float BurstCooldown => 18f;
		public override int Combo => 5;
		protected override int ChargedMana => 8;
		protected override float ChargedTime => 1.3f;

		public override int Stars => 4;

		protected override float Pace(Player p, ArmState s) => s.stance > 0 ? 1.15f : 1f;

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			Bolt(p, p.MountedCenter + aim * 20f, aim * 22f, 1.5f, Attack.Skill, Element, Look.Spike, Fly.Straight, pierce: -1, strong: true);
			s.stance = 720;
			s.count[0] = 0;
			Sound(SoundID.Item5, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			E(p).Heal(p.statLifeMax2 * 0.12f);
			s.clock[1] = 900;
			Sound(SoundID.Item29, p.Center);
		}

		public override void HoldArm(Player p, ArmState s) {
			if (s.stance > 0) p.GetCritChance(DamageClass.Generic) += 4f * s.count[0];
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			ArmState s = S(p);
			if (shot.kind == Attack.Skill) s.count[0] = Math.Min(5, s.count[0] + 1);
			if (s.clock[1] <= 0 || s.time > 0) return;
			s.time = 120;
			E(p).Heal(p.statLifeMax2 * 0.015f);
		}
	}
}
