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
	/// <summary>Wind tome of a veterinarian. Hold still, it only hurts the first time.</summary>
	public class BeastDoctorsNotes : ElementalArm
	{
		public override Element Element => Element.Wind;
		public override Grip Grip => Grip.Tome;
		public override ArmStyle Style => ArmStyle.Mender;
		protected override int Speed => 20;
		protected override float SkillCooldown => 14f;
		protected override float BurstCooldown => 16f;
		public override int Combo => 3;
		protected override int ChargedMana => 10;
		protected override float ChargedTime => 1.4f;

		public override int Stars => 4;

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			Vector2 at = Cursor(p, 40f);
			Later(p, 10, () => Blast(p, at, 5f, 1.8f, Attack.Charged, Element, 5f));
		}

		protected override void Normal(Player p, ArmState s, Vector2 aim, int step) {
			Bolt(p, p.MountedCenter + aim * 16f, aim * 11f, step == Combo - 1 ? 1.3f : 1f, Attack.Normal, Element, Look.Crescent, Fly.Homing);
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			Blast(p, p.Center, 6f, 1.2f, Attack.Skill, Element, 4f);
			s.stance = 360;
			p.velocity.Y = -8f;
			Sound(SoundID.Item24, p.Center);
		}

		public override void StanceEnd(Player p, ArmState s) {
			Alight(p);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Vector2 at = Cursor(p, 40f);
			Element found = Found(at, 9f, Element.None);
			Pull(at, 14f, 11f);
			Blast(p, at, 7f, 2.2f, Attack.Burst, Element, 0f);
			if (found != Element.None) Later(p, 24, () => Blast(p, at, 7f, 1f, Attack.Burst, found, 2f));
			Sound(SoundID.Item66, at);
		}

		public override void HoldArm(Player p, ArmState s) {
			E(p).reaction[(int)Reaction.Swirl] += 0.25f;
			E(p).reaction[(int)Reaction.Electrocharge] += 0.25f;
			if (s.stance > 0) Hover(p, 6f);
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			ArmState s = S(p);
			if (s.stance <= 0 || shot.kind != Attack.Normal || s.time > 0) return;
			s.time = 60;
			E(p).Heal(p.statLifeMax2 * 0.015f);
		}
	}
}
