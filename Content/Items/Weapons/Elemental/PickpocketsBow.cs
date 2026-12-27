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
	/// <summary>Wind bow of a treasure hunter: hers, yours, it's all the same.</summary>
	public class PickpocketsBow : ElementalArm
	{
		public override Element Element => Element.Wind;
		public override Grip Grip => Grip.Bow;
		public override ArmStyle Style => ArmStyle.Caller;
		protected override int Speed => 17;
		protected override float SkillCooldown => 12f;
		protected override float BurstCooldown => 17f;
		public override int Combo => 4;
		protected override int ChargedMana => 8;
		protected override float ChargedTime => 2.0f;

		public override int Stars => 4;

		public override Light Light => Light.Moon;

		protected override void Normal(Player p, ArmState s, Vector2 aim, int step) {
			base.Normal(p, s, aim, step);
			if (s.clock[2] > 0) Bolt(p, p.MountedCenter + aim * 20f, aim.RotatedByRandom(0.4f) * 11f, 0.5f, Attack.Skill, (Element)s.count[2], Look.Splash, Fly.Homing);
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			p.velocity = aim * 15f;
			p.SetImmuneTimeForAllTypes(12);
			Blast(p, p.Center + aim * 50f, 4f, 1.3f, Attack.Skill, Element, 3f);
			Element found = Found(p.Center, 20f, Element.None);
			if (found == Element.None) Later(p, 12, () => Blast(p, p.Center, 5f, 1.2f, Attack.Skill, Element, 4f));
			else {
				s.count[2] = (int)found;
				s.clock[2] = 480;
			}
			Sound(SoundID.Item24, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Blast(p, p.Center, 6f, 1.6f, Attack.Burst, Element, 4f);
			Summon<ScrapMouse>(p, p.Center, Vector2.Zero, 0f, Attack.Burst);
			Sound(SoundID.Item37, p.Center);
		}
	}
}
