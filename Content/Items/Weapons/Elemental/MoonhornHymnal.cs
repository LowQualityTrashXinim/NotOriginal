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
	/// <summary>Grass tome sung under antlers and the moon: every seed that opens, opens louder.</summary>
	public class MoonhornHymnal : ElementalArm
	{
		public override Element Element => Element.Grass;
		public override Grip Grip => Grip.Tome;
		public override ArmStyle Style => ArmStyle.Reactor;
		protected override int Speed => 22;
		protected override float SkillCooldown => 14f;
		protected override float BurstCooldown => 17f;
		public override int Combo => 3;
		protected override int ChargedMana => 10;
		protected override float ChargedTime => 1.4f;

		public override Light Light => Light.Moon;

		protected override void Normal(Player p, ArmState s, Vector2 aim, int step) {
			Bolt(p, p.MountedCenter + aim * 16f, aim * 11f, step == Combo - 1 ? 1.3f : 1f, Attack.Normal, Element, Look.Leaf, Fly.Homing);
		}

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			p.velocity = new Vector2(p.velocity.X * 0.5f + p.direction * 6f, -11f);
			p.fallStart = (int)(p.position.Y / 16f);
			Blast(p, p.Bottom, 5f, 1.6f, Attack.Charged, Element, 5f);
			p.AddBuff(BuffID.Featherfall, 120);
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			int dew = down ? E(p).dew : 0;
			if (down) E(p).dew = 0;
			Blast(p, p.Center, 7f, 1.5f + 1.2f * dew, Attack.Skill, Element, 3f);
			Summon<MoonGlade>(p, p.Center, Vector2.Zero, 0f, Attack.Skill);
			if (dew > 0) {
				s.count[3] = dew;
				s.clock[3] = 900;
			}
			Sound(SoundID.Item29, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			ElementPlayer e = E(p);
			e.hymn = 18 + 6 * s.count[3];
			s.count[3] = 0;
			e.hymnTime = 900;
			e.hymnPower = C(p, 2) ? 1f : 0.6f;
			Sound(SoundID.Item35 with { Pitch = -0.3f }, p.Center);
			for (int i = 0; i < 40; i++) Dust.NewDustPerfect(p.Center, DustID.GreenFairy, Main.rand.NextVector2CircularEdge(9f, 9f), 0, default, 1.5f).noGravity = true;
		}

		public override void HoldArm(Player p, ArmState s) {
			if (E(p).hymn > 0 && C(p, 2)) E(p).moonBoost += 0.3f;
		}

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			ArmState s = S(p);
			if (shot.kind == Attack.Skill) m.SourceDamage += Math.Min(0.5f, 0.001f * E(p).mastery);
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			ArmState s = S(p);
			if (!C(p, 6) || shot.kind != Attack.Normal || E(p).hymn <= 0 || s.time > 0) return;
			s.time = 20;
			E(p).hymn--;
			Arms.Blast(p, target.Center, 3f, shot, 0.7f, Element, Attack.Skill, 1f);
		}

		public override void AnyReaction(Player p, ArmState s, Reaction r, Element with, NPC target) {
			if (!C(p, 1) || !E(p).blessed || s.clock[1] > 0) return;
			s.clock[1] = 120;
			E(p).Heal(p.statLifeMax2 * 0.025f);
		}

		public override (int now, int max) Gauge(Player p, ArmState s) => (E(p).dew, 3);
	}
}
