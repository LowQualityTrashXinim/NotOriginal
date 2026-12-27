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
	/// <summary>Fire greatsword of a festival dancer: up on the poles, down on the drum.</summary>
	public class LanternDanceCleaver : ElementalArm
	{
		public override Element Element => Element.Fire;
		public override Grip Grip => Grip.Greatsword;
		public override ArmStyle Style => ArmStyle.Diver;
		protected override int Speed => 30;
		protected override float SkillCooldown => 6f;
		protected override float BurstCooldown => 15f;
		public override int Combo => 4;
		protected override int ChargedMana => 12;
		protected override float ChargedTime => 1.3f;

		public override int Stars => 4;

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			p.velocity = new Vector2(aim.X * 9f, -14f);
			s.clock[1] = 180;
			Sound(SoundID.Item24, p.Center);
		}

		public override void Land(Player p) {
			ArmState s = S(p);
			if (s.clock[1] <= 0) {
				base.Land(p);
				return;
			}
			s.clock[1] = 0;
			Blast(p, p.Bottom, 7f, 3f, Attack.Plunge, Element, 8f);
			Sound(SoundID.Item74, p.Bottom);
			if (s.stance > 0 && p.statLife > p.statLifeMax2 / 2) s.skill = Math.Min(s.skill, 1);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Blast(p, p.Center, 7f, 2.6f, Attack.Burst, Element, 4f);
			E(p).Heal(p.statLifeMax2 * 0.12f);
			s.stance = 720;
			s.skill = Math.Min(s.skill, 1);
			Sound(SoundID.Item74, p.Center);
		}
	}
}
