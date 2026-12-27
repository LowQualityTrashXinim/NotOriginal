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
	/// <summary>Wind tome bound to a bell. The hammer comes separately, and faster.</summary>
	public class WitchHuntersBell : ElementalArm
	{
		public override Element Element => Element.Wind;
		public override Grip Grip => Grip.Tome;
		public override ArmStyle Style => ArmStyle.Caller;
		protected override int Speed => 23;
		protected override float SkillCooldown => 10f;
		protected override float BurstCooldown => 18f;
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

		protected override bool SkillReady(Player p, ArmState s) => s.skill <= 0 || s.clock[2] > 0;

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			if (s.clock[2] > 0) {
				Element e = (Element)s.count[2];
				s.count[2] = s.clock[2] = 0;
				Vector2 at = Cursor(p, 36f);
				Later(p, 8, () => Blast(p, at, 5f, 2.3f, Attack.Skill, e, 6f));
				E(p).Rally(0.2f, 5f);
				Sound(SoundID.Item37, p.Center);
				return;
			}
			s.skill = Cool(p, SkillCooldown);
			s.clock[1] = 60;
			Blast(p, p.Center, 6f, 1.6f, Attack.Skill, Element, 4f);
			Sound(SoundID.Item35, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Blast(p, p.Center, 7f, 1.7f, Attack.Burst, Element, 4f);
			Summon<TollingBell>(p, p.Center, Vector2.Zero, 0f, Attack.Burst);
			Sound(SoundID.Item35, p.Center);
		}

		public override void AnyReaction(Player p, ArmState s, Reaction r, Element with, NPC target) {
			if (r != Reaction.Swirl || s.clock[1] <= 0) return;
			s.clock[1] = 0;
			s.count[2] = (int)with;
			s.clock[2] = 360;
		}

		public override (int now, int max) Gauge(Player p, ArmState s) => (s.clock[2] > 0 ? 1 : 0, 1);
	}
}
