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
	/// <summary>Lightning spear with weights on both ends. Three more. Two more. One more.</summary>
	public class TrainersBarbell : ElementalArm
	{
		public override Element Element => Element.Lightning;
		public override Grip Grip => Grip.Spear;
		public override ArmStyle Style => ArmStyle.Charger;
		protected override int Speed => 19;
		protected override float SkillCooldown => 13f;
		protected override float BurstCooldown => 18f;
		public override int Combo => 5;
		protected override int ChargedMana => 8;
		protected override float ChargedTime => 1.3f;

		public override int Stars => 4;

		protected override bool FreeCharge(Player p, ArmState s) => s.clock[2] > 0;

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			if (s.clock[2] <= 0) {
				base.Charged(p, s, aim);
				return;
			}
			s.clock[2] = 0;
			Swing(p, aim, SwingMode.Down, 0.4f, Attack.Charged);
			Later(p, 8, () => {
				Blast(p, p.Bottom, 6f, 2.8f, Attack.Charged, Element, 7f);
				Sound(SoundID.Item122, p.Center);
			});
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			p.velocity = aim * 18f;
			p.SetImmuneTimeForAllTypes(14);
			Swing(p, aim, SwingMode.Thrust, 1.5f, Attack.Skill, 16, 1.2f, Element, true);
			s.clock[2] = 300;
			s.stance = 480;
			Sound(SoundID.Item74, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Blast(p, p.Center, 7f, 2.4f, Attack.Burst, Element, 7f);
			E(p).Rally(s.count[3] >= 960 ? 0.25f : 0.15f, 12f);
			Sound(SoundID.Item122, p.Center);
		}

		public override void HoldArm(Player p, ArmState s) {
			// Pixels moved, in windows of 10 seconds.
			if (s.clock[3] <= 0) {
				s.clock[3] = 600;
				s.count[3] = 0;
			}
			s.count[3] = Math.Min(960, s.count[3] + (int)p.velocity.Length());
			if (s.stance <= 0) return;
			p.moveSpeed += 0.4f;
			p.maxRunSpeed += 2f;
			p.accRunSpeed += 2f;
		}

		public override (int now, int max) Gauge(Player p, ArmState s) => (s.count[3] / 16, 60);
	}
}
