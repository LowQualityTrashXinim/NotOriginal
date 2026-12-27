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
	/// <summary>Grass tome of a woman who owns every secret in town: deals in shadows, and always plays two moves ahead.</summary>
	public class SerpentsWager : ElementalArm
	{
		public override Element Element => Element.Grass;
		public override Grip Grip => Grip.Tome;
		public override ArmStyle Style => ArmStyle.Charger;
		protected override int Speed => 24;
		protected override float SkillCooldown => 9f;
		protected override float BurstCooldown => 16f;
		public override int Combo => 4;
		protected override int ChargedMana => 14;
		protected override float ChargedTime => 1.4f;

		public override Light Light => Light.Moon;

		public override int Charges => 2;
		protected override bool FreeCharge(Player p, ArmState s) => s.stance > 0 && E(p).dew > 0;

		protected override void Normal(Player p, ArmState s, Vector2 aim, int step) {
			Bolt(p, p.MountedCenter + aim * 16f, aim * 11f, step == Combo - 1 ? 1.3f : 1f, Attack.Normal, Element, Look.Leaf, Fly.Homing);
		}

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			Vector2 at = Cursor(p, 40f);
			foreach (Projectile o in Main.ActiveProjectiles) {
				if (o.owner != p.whoAmI || o.ModProjectile is not SeedCore seed || o.Distance(p.Center) > 480f) continue;
				seed.Take();
				Veil(p, s, 1);
			}
			if (s.stance <= 0 || E(p).dew <= 0) {
				Later(p, 10, () => Blast(p, at, 5f, 1.8f, Attack.Charged, Element, 4f));
				return;
			}
			E(p).dew--;
			float more = C(p, 1) ? 1.35f : 1f;
			for (int i = 0; i < 2; i++) Later(p, 6 + i * 8, () => Blast(p, at, 5f, 0.9f * more, Attack.Charged, Element, 2f));
			Later(p, 24, () => Blast(p, at, 6f, 1.3f * more, Attack.Charged, Element, 4f));
			if (C(p, 6)) Later(p, 34, () => Blast(p, at, 7f, 1.5f, Attack.Charged, Element, 4f));
		}

		void Veil(Player p, ArmState s, int n) {
			s.count[2] = Math.Min(C(p, 2) ? 5 : 3, s.count[2] + n);
			s.clock[2] = C(p, 2) ? 840 : 540;
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			Spend(p, s);
			p.velocity = aim * 16f;
			p.SetImmuneTimeForAllTypes(14);
			Blast(p, p.Center + aim * 60f, 5f, 1.3f, Attack.Skill, Element, 3f);
			s.stance = 540;
			E(p).moon = 900;
			E(p).dew = Math.Min(3, E(p).dew + 1);
			if (C(p, 2)) Veil(p, s, 2);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			float mult = 2.8f + 0.7f * s.count[2];
			s.count[2] = s.clock[2] = 0;
			Blast(p, p.Center + aim * 90f, 9f, mult, Attack.Burst, Element, 5f);
			Sound(SoundID.Item103, p.Center);
		}

		public override void HoldArm(Player p, ArmState s) {
			ElementPlayer e = E(p);
			if (s.count[2] >= 3) e.mastery += s.count[2] >= 5 ? 120f : 60f;
			if (C(p, 6)) e.moonBoost += 0.2f;
			if (s.stance <= 0) return;
			if (s.stance % (C(p, 4) ? 180 : 240) == 0) e.dew = Math.Min(3, e.dew + 1);
			if (C(p, 4) && s.stance % 30 == 0) foreach (NPC n in Near(p.Center, 14f)) Weaken(n, Element, 270);
		}

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			ArmState s = S(p);
			if (shot.kind == Attack.Charged) m.SourceDamage += 0.12f * s.count[2];
		}

		public override (int now, int max) Gauge(Player p, ArmState s) => (s.stance > 0 || E(p).dew > 0 ? E(p).dew : 0, 3);
	}
}
