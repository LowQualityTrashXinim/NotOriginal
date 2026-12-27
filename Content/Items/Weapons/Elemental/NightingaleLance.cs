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
	/// <summary>Stone spear of a night guard, and a small bird that knows the way home.</summary>
	public class NightingaleLance : ElementalArm
	{
		public override Element Element => Element.Stone;
		public override Grip Grip => Grip.Spear;
		public override ArmStyle Style => ArmStyle.Reactor;
		protected override int Speed => 19;
		protected override float SkillCooldown => 11f;
		protected override float BurstCooldown => 17f;
		public override int Combo => 5;
		protected override int ChargedMana => 8;
		protected override float ChargedTime => 1.3f;

		public override int Stars => 4;

		public override Light Light => Light.Moon;

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			Bolt(p, p.Center - Vector2.UnitY * 40f, aim * 14f, 0.1f, Attack.Skill, Element, Look.Crescent, Fly.Homing, 3f, 2f, strong: true).Projectile.tileCollide = false;
			s.stance = 900;
			Sound(SoundID.Item32, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Blast(p, p.Center, 7f, 2.0f, Attack.Burst, Element, 4f);
			Summon<SongBird>(p, p.Center, Vector2.Zero, 0f, Attack.Burst);
			s.stance = 900;
			Sound(SoundID.Item35, p.Center);
		}

		public override void HoldArm(Player p, ArmState s) {
			if (s.stance <= 0) return;
			p.GetCritChance(DamageClass.Generic) += 8f;
			E(p).mastery += 50f;
		}
	}
}
