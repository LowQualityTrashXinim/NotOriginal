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
	/// <summary>Ice sword of a hunter from the dark between stars: cold reactions tear holes, and she drinks them.</summary>
	public class VoidfinLongsword : ElementalArm
	{
		public override Element Element => Element.Ice;
		public override Grip Grip => Grip.Sword;
		public override ArmStyle Style => ArmStyle.Flurry;
		protected override int Speed => 13;
		protected override float SkillCooldown => 14f;
		protected override float BurstCooldown => 16f;

		protected override Element Infusion(Player p, ArmState s) => s.stance > 0 ? Element : Element.None;
		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			Swing(p, aim, SwingMode.Spin, 1.5f, Attack.Charged, reach: 1.2f);
			foreach (Projectile o in Main.ActiveProjectiles) {
				if (o.owner != p.whoAmI || o.ModProjectile is not VoidRift || o.Distance(p.Center) > 352f) continue;
				Vector2 from = o.Center;
				o.Kill();
				s.count[2] = Math.Min(3, s.count[2] + 1);
				s.clock[2] = 720;
				for (int i = 0; i < 12; i++) Dust.NewDustPerfect(Vector2.Lerp(from, p.Center, i / 12f), DustID.PurpleTorch, Vector2.Zero, 0, default, 1.4f).noGravity = true;
				if (C(p, 1)) Bolt(p, from, (Main.MouseWorld - from).SafeNormalize(aim) * 14f, 1.3f, Attack.Charged, Element, Look.Crescent, Fly.Homing, pierce: 3, strong: true).Projectile.tileCollide = false;
			}
		}

		protected override void Normal(Player p, ArmState s, Vector2 aim, int step) {
			base.Normal(p, s, aim, step);
			if (!C(p, 6) || s.stance <= 0 || s.count[2] <= 0 || step is not (2 or 4)) return;
			s.count[2]--;
			for (int i = -1; i <= 1; i++) Bolt(p, p.MountedCenter + aim * 20f, aim.RotatedBy(i * 0.2f) * 16f, 0.55f, Attack.Normal, Element, Look.Crescent, Fly.Straight, pierce: 3);
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			p.velocity = aim * 18f;
			p.SetImmuneTimeForAllTypes(14);
			Swing(p, aim, SwingMode.Thrust, 1.2f, Attack.Skill, 14, 1.2f, Element, true);
			s.stance = 600;
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			float mult = 3f + 0.4f * s.count[2] + (C(p, 2) ? 0.8f : 0f);
			p.SetImmuneTimeForAllTypes(24);
			for (int i = 0; i < 3; i++) Later(p, 4 + i * 7, () => Blast(p, p.Center + aim * 50f, 9f, mult / 3f, Attack.Burst, Element, 3f));
			if (C(p, 2)) E(p).Rally(0.2f, 12f);
			if (s.stance <= 0) return;
			s.count[3] = 10;
			s.clock[3] = 600;
		}

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			ArmState s = S(p);
			if (shot.kind != Attack.Normal) return;
			m.SourceDamage += (C(p, 4) ? 0.18f : 0.12f) * s.count[2];
			if (s.count[3] > 0) m.SourceDamage += 0.45f;
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			ArmState s = S(p);
			if (shot.kind == Attack.Normal && s.count[3] > 0) s.count[3]--;
		}

		public override void AnyReaction(Player p, ArmState s, Reaction r, Element with, NPC target) {
			if (s.time > 0 || !(r is Reaction.Freeze or Reaction.Superconduct || with == Element.Ice && r is Reaction.Swirl or Reaction.Crystallize)) return;
			s.time = 150;
			int count = 0;
			foreach (Projectile o in Main.ActiveProjectiles) if (o.owner == p.whoAmI && o.ModProjectile is VoidRift) count++;
			if (count < 3) Summon<VoidRift>(p, target.Center + Main.rand.NextVector2Circular(60f, 40f), Vector2.Zero, 0f, Attack.Skill, one: false);
		}

		public override (int now, int max) Gauge(Player p, ArmState s) => (s.count[2], 3);
	}
}
