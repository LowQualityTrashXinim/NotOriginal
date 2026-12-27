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
	/// <summary>Ice greatsword that winds up a machine: let the clockwork do the shooting, and mind the heat.</summary>
	public class GreatWindingKey : ElementalArm
	{
		public override Element Element => Element.Ice;
		public override Grip Grip => Grip.Greatsword;
		public override ArmStyle Style => ArmStyle.Charger;
		protected override int Speed => 32;
		protected override float SkillCooldown => 13f;
		protected override float BurstCooldown => 17f;
		public override int Combo => 3;
		protected override int ChargedMana => 20;
		protected override float ChargedTime => 1.2f;

		public override Light Light => Light.Star;

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			Summon<ClockTurret>(p, p.Center, Vector2.Zero, 0f, Attack.Charged);
			Swing(p, aim, SwingMode.Up, 0.6f, Attack.Charged);
			Sound(SoundID.Item61, p.Center);
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			int cooled = Math.Min(360, s.time2);
			s.time2 -= cooled;
			s.count[3] = Math.Min(6, s.count[3] + cooled / 60);
			s.clock[3] = 1800;
			s.stance = 360;
			p.velocity.Y = -8f;
			for (int i = -1; i <= 1; i += 2) Bolt(p, p.MountedCenter, aim.RotatedBy(i * 0.4f) * 13f, 0.9f, Attack.Skill, Element, Look.Spike, Fly.Homing, strong: true);
		}

		public override void StanceEnd(Player p, ArmState s) {
			Alight(p);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Vector2 at = Cursor(p, 45f);
			float mult = 3f + 0.25f * s.count[3];
			s.count[3] = 0;
			for (int i = 0; i < 8; i++) Later(p, i * 4, () => Bolt(p, p.MountedCenter - Vector2.UnitY * 30f, Main.rand.NextVector2CircularEdge(11f, 11f), 0.35f, Attack.Burst, Element, Look.Spike, Fly.Homing).Projectile.tileCollide = false);
			Later(p, 44, () => {
				Blast(p, at, 9f, mult, Attack.Burst, Element, 8f);
				for (int i = 0; i < 40; i++) Dust.NewDustPerfect(at - new Vector2(Main.rand.NextFloat(-20f, 20f), i * 18f), DustID.IceTorch, Vector2.Zero, 0, default, 2f).noGravity = true;
				Sound(SoundID.Item122, at);
			});
		}

		public override void HoldArm(Player p, ArmState s) {
			if (s.stance > 0) Hover(p, 6f);
		}

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			ArmState s = S(p);
			if (C(p, 2) && shot.kind == Attack.Charged) m.CritDamage += 0.5f;
		}

		public override void AnyReaction(Player p, ArmState s, Reaction r, Element with, NPC target) {
			if (!C(p, 4) || !E(p).blessed || s.clock[4] > 0) return;
			s.clock[4] = 240;
			Blast(p, target.Center, 5f, 1.2f, Attack.Skill, Element, 3f);
		}

		public override (int now, int max) Gauge(Player p, ArmState s) => (s.time2 * 100 / ClockTurret.Max, 100);
	}
}
