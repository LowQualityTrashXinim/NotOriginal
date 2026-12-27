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
	/// <summary>Fire sword of an adventurer who has fallen into every hole there is, and climbed out again.</summary>
	public class ThirteenthVenture : ElementalArm
	{
		public override Element Element => Element.Fire;
		public override Grip Grip => Grip.Sword;
		public override ArmStyle Style => ArmStyle.Finisher;
		protected override int Speed => 18;
		protected override float SkillCooldown => 6f;
		protected override float BurstCooldown => 16f;
		public override int Combo => 5;
		protected override int ChargedMana => 8;
		protected override float ChargedTime => 1.3f;

		public override int Stars => 4;

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			EmberCircle circle = Find<EmberCircle>(p);
			s.skill = Cool(p, circle != null && p.Distance(circle.Projectile.Center) < EmberCircle.Radius * 16f ? 3f : SkillCooldown);
			Swing(p, aim, SwingMode.Up, 0.4f, Attack.Skill, 16, 1.2f, Element, true);
			Blast(p, p.Center + aim * 46f, 4f, 1.4f, Attack.Skill, Element, 4f);
			Sound(SoundID.Item20, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Blast(p, p.Center, 7f, 2.2f, Attack.Burst, Element, 4f);
			Summon<EmberCircle>(p, p.Center, Vector2.Zero, 0f, Attack.Burst);
			Sound(SoundID.Item74, p.Center);
		}
	}
}
