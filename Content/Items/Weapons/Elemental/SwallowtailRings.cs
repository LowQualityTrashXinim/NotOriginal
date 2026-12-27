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
	/// <summary>Wind tome with two rattan rings on its cover, woven to come back.</summary>
	public class SwallowtailRings : ElementalArm
	{
		public override Element Element => Element.Wind;
		public override Grip Grip => Grip.Tome;
		public override ArmStyle Style => ArmStyle.Guardian;
		protected override int Speed => 22;
		protected override float SkillCooldown => 14f;
		protected override float BurstCooldown => 15f;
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
			Element found = Found(p.Center, 8f, Element.None);
			Pull(p.Center, 12f, 9f);
			Blast(p, p.Center, 6f, 1.4f, Attack.Skill, Element, 0f);
			E(p).Shield(p.statLifeMax2 * 14 / 100, 720);
			if (found != Element.None) Later(p, 12, () => Blast(p, p.Center, 6f, 0.9f, Attack.Skill, found, 2f));
			p.velocity.Y = -8f;
			Sound(SoundID.Item66, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			for (int i = 0; i < 3; i++) Later(p, i * 14, () => {
				Pull(p.Center, 13f, 10f);
				Blast(p, p.Center, 8f, 0.8f, Attack.Burst, Element, 0f);
			});
			Sound(SoundID.Item66, p.Center);
		}

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			ArmState s = S(p);
			if (shot.kind is Attack.Skill or Attack.Burst) m.SourceDamage += Math.Min(0.25f, 0.0005f * (p.statLifeMax2 - 100));
		}
	}
}
