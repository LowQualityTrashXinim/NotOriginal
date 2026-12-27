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
	/// <summary>Fire tome of a quiet voice from above: a shield, courage, and a lamp that answers you.</summary>
	public class StairwayOfEmbers : ElementalArm
	{
		public override Element Element => Element.Fire;
		public override Grip Grip => Grip.Tome;
		public override ArmStyle Style => ArmStyle.Caller;
		protected override int Speed => 22;
		protected override float SkillCooldown => 16f;
		protected override float BurstCooldown => 18f;
		public override int Combo => 3;
		protected override int ChargedMana => 12;
		protected override float ChargedTime => 1.4f;

		protected override void Normal(Player p, ArmState s, Vector2 aim, int step) {
			Bolt(p, p.MountedCenter + aim * 16f, aim * 11f, step == Combo - 1 ? 1.3f : 1f, Attack.Normal, Element, Look.Splash, Fly.Homing);
		}

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			Vector2 at = Cursor(p, 40f);
			Later(p, 10, () => Blast(p, at, 5f, 1.8f, Attack.Charged, Element, 5f));
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			Blast(p, p.Center, 6f, 1.3f, Attack.Skill, Element, 4f);
			E(p).Shield(p.statLifeMax2 * 18 / 100, 900);
			E(p).Rally(C(p, 2) ? 0.26f : 0.16f, 20f);
			Sound(SoundID.Item29, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Blast(p, p.Center, 9f, 2.2f, Attack.Burst, Element, 4f);
			Summon<SeraphLamp>(p, p.Center, Vector2.Zero, 0f, Attack.Burst);
			Sound(SoundID.Item45, p.Center);
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			ArmState s = S(p);
			if (C(p, 2) && shot.kind == Attack.Burst) Weaken(target, shot.element, 300);
		}
	}
}
