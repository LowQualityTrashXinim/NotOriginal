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
	/// <summary>Lightning tome of a librarian. Return your books.</summary>
	public class OverdueNotice : ElementalArm
	{
		public override Element Element => Element.Lightning;
		public override Grip Grip => Grip.Tome;
		public override ArmStyle Style => ArmStyle.Charger;
		protected override int Speed => 25;
		protected override float SkillCooldown => 11f;
		protected override float BurstCooldown => 18f;
		public override int Combo => 3;
		protected override int ChargedMana => 10;
		protected override float ChargedTime => 1.4f;

		public override int Stars => 4;

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			Vector2 at = Cursor(p, 40f);
			Later(p, 10, () => Blast(p, at, 5f, 1.8f, Attack.Charged, Element, 5f));
		}

		protected override void Normal(Player p, ArmState s, Vector2 aim, int step) {
			Bolt(p, p.MountedCenter + aim * 16f, aim * 11f, step == Combo - 1 ? 1.3f : 1f, Attack.Normal, Element, Look.Splash, Fly.Homing);
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			float mult = 1f + 0.8f * s.count[2];
			s.count[2] = s.clock[2] = 0;
			Blast(p, p.Center, 9f, mult, Attack.Skill, Element, 5f);
			Sound(SoundID.Item122, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Summon<LightningRose>(p, Cursor(p, 30f), Vector2.Zero, 0f, Attack.Burst);
			Sound(SoundID.Item93, p.Center);
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			ArmState s = S(p);
			if (shot.kind != Attack.Charged || s.time > 0) return;
			s.time = 10;
			s.count[2] = Math.Min(3, s.count[2] + 1);
			s.clock[2] = 720;
		}

		public override (int now, int max) Gauge(Player p, ArmState s) => (s.count[2], 3);
	}
}
