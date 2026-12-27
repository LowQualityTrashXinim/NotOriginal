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
	/// <summary>Lightning gauntlets of a wrestler on a farm: charge, leap, and come down on them with everything.</summary>
	public class BullrushGauntlets : ElementalArm
	{
		public override Element Element => Element.Lightning;
		public override Grip Grip => Grip.Fists;
		public override ArmStyle Style => ArmStyle.Diver;
		protected override int Speed => 15;
		protected override float SkillCooldown => 8f;
		protected override float BurstCooldown => 14f;
		public override int Combo => 4;
		protected override int ChargedMana => 8;
		protected override float ChargedTime => 1.4f;

		public override int Charges => 2;
		protected override bool FreeCharge(Player p, ArmState s) => s.count[3] > 0;

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			s.count[3] = 0;
			p.velocity = new Vector2(aim.X * 7f, -12f);
			Swing(p, aim, SwingMode.Up, 1.5f, Attack.Charged, 18, 1.5f, Element, true);
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			Spend(p, s);
			p.velocity = aim * 18f;
			p.SetImmuneTimeForAllTypes(14);
			Swing(p, aim, SwingMode.Thrust, 1.3f, Attack.Skill, 16, 1.6f, Element, true);
			s.count[3] = 1;
			s.clock[3] = 300;
			Sound(SoundID.Item74, p.Center);
		}

		public override void Land(Player p) {
			ArmState s = S(p);
			bool passion = s.stance > 0, hit = Near(p.Bottom, passion ? 9f : 7f).Count > 0;
			float mult = passion ? 3.4f : 2.1f;
			if (s.clock[1] > 0) mult += 0.8f;
			if (s.clock[4] > 0 && !passion) mult += 1.8f;
			s.clock[1] = s.clock[4] = 0;
			Slam(p, passion ? 9f : 7f, mult);
			if (!hit) return;
			if (C(p, 1)) s.clock[1] = 300;
			if (passion) {
				Cut(ref s.burst, 4f);
				if (C(p, 2)) Mana(p, 25);
				return;
			}
			if (s.time2 <= 0) s.stacks = 0;
			s.time2 = 600;
			if (++s.stacks < 2) return;
			s.stacks = 0;
			s.stance = 720;
			Sound(SoundID.Roar with { Volume = 0.5f, Pitch = 0.4f }, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			bool passion = s.stance > 0;
			p.velocity = aim * 18f;
			p.SetImmuneTimeForAllTypes(24);
			Later(p, 12, () => Blast(p, p.Center, 7f, (passion ? 4.5f : 3.2f) * (C(p, 4) && passion ? 1.4f : 1f), Attack.Burst, Element, 9f));
			if (C(p, 4) && !passion) s.clock[4] = 900;
			s.stance = 720;
			Sound(SoundID.Item92, p.Center);
		}

		public override void HoldArm(Player p, ArmState s) {
			if (C(p, 2) && s.stance > 0) p.noKnockback = true;
		}

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			ArmState s = S(p);
			if (!C(p, 6) || shot.kind is not (Attack.Plunge or Attack.Burst)) return;
			if (Main.rand.NextBool(10)) m.SetCrit();
			m.CritDamage += 0.6f;
		}

		public override (int now, int max) Gauge(Player p, ArmState s) => (s.stacks, s.stance > 0 ? 0 : 2);
	}
}
