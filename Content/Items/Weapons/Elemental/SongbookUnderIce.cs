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
	/// <summary>Water tome of a singer below a frozen lake: a song for you, a horn for the others.</summary>
	public class SongbookUnderIce : ElementalArm
	{
		public override Element Element => Element.Water;
		public override Grip Grip => Grip.Tome;
		public override ArmStyle Style => ArmStyle.Mender;
		protected override int Speed => 22;
		protected override float SkillCooldown => 16f;
		protected override float BurstCooldown => 17f;
		public override int Combo => 4;
		protected override int ChargedMana => 12;
		protected override float ChargedTime => 1.4f;

		public override Light Light => Light.Star;

		protected override void Normal(Player p, ArmState s, Vector2 aim, int step) {
			Bolt(p, p.MountedCenter + aim * 16f, aim * 11f, step == Combo - 1 ? 1.3f : 1f, Attack.Normal, Element, Look.Splash, Fly.Homing);
		}

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			Bolt(p, p.MountedCenter + aim * 16f, aim * 10f - Vector2.UnitY * 3f, 0.3f, Attack.Charged, Element, Look.Splash, Fly.Lob, 5f, 1.8f, strong: true).Projectile.scale = 1.5f;
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			Blast(p, p.Center, 6f, 1.4f, Attack.Skill, Element, 3f);
			Summon<SirenHorn>(p, p.Center, aim * 8f, 0.6f, Attack.Skill);
			Sound(SoundID.Item26 with { Pitch = -0.4f }, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Blast(p, p.Center, 9f, Find<SirenHorn>(p) != null ? 4.2f : 3f, Attack.Burst, Element, 6f);
			Sound(SoundID.Item84, p.Center);
		}

		public override void HoldArm(Player p, ArmState s) {
			p.waterWalk = true;
		}

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			ArmState s = S(p);
			if (C(p, 2) && shot.element is Element.Water or Element.Ice && Find<SirenHorn>(p) != null) m.CritDamage += 0.4f;
		}

		public override void AnyReaction(Player p, ArmState s, Reaction r, Element with, NPC target) {
			if (E(p).blessed && r == Reaction.Swirl && Find<SirenHorn>(p) != null) Weaken(target, Element.Wind, 360);
		}
	}
}
