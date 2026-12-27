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
	/// <summary>Water sword of a deacon who takes his duties lightly, and his friends seriously.</summary>
	public class DeaconsPsalm : ElementalArm
	{
		public override Element Element => Element.Water;
		public override Grip Grip => Grip.Sword;
		public override ArmStyle Style => ArmStyle.Guardian;
		protected override int Speed => 17;
		protected override float SkillCooldown => 10f;
		protected override float BurstCooldown => 18f;
		public override int Combo => 5;
		protected override int ChargedMana => 8;
		protected override float ChargedTime => 1.3f;

		public override int Stars => 4;

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			Vector2 at = Cursor(p, 40f);
			Blast(p, at, 5f, 1.8f, Attack.Skill, Element, 4f);
			if (p.Distance(at) < 80f) {
				p.velocity.Y = -15f;
				p.fallStart = (int)(p.position.Y / 16f);
			}
			Sound(SoundID.Item84, at);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Blast(p, p.Center, 7f, 2.2f, Attack.Burst, Element, 4f);
			E(p).Shield(p.statLifeMax2 * 12 / 100, 720);
			s.stance = 720;
			s.stacks = s.count[3] = 0;
			Sound(SoundID.Item84, p.Center);
		}

		protected override float Pace(Player p, ArmState s) => s.stance > 0 ? 1.12f : 1f;

		public override void HoldArm(Player p, ArmState s) {
			if (s.stance <= 0 || s.stacks <= 0 || E(p).shield > 0) return;
			s.stacks--;
			E(p).Shield(p.statLifeMax2 * 8 / 100, s.stance);
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			ArmState s = S(p);
			if (s.stance <= 0 || shot.kind != Attack.Normal || ++s.count[3] < 4) return;
			s.count[3] = 0;
			s.stacks = Math.Min(3, s.stacks + 1);
		}

		public override (int now, int max) Gauge(Player p, ArmState s) => (s.stacks, s.stance > 0 ? 3 : 0);
	}
}
