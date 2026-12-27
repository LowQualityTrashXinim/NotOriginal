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
	/// <summary>Lightning sword of someone who stood in front of eternity and disagreed.</summary>
	public class OutlandersThunder : ElementalArm
	{
		public override Element Element => Element.Lightning;
		public override Grip Grip => Grip.Sword;
		public override ArmStyle Style => ArmStyle.Flurry;
		protected override int Speed => 15;
		protected override float SkillCooldown => 12f;
		protected override float BurstCooldown => 17f;

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			Swing(p, aim, SwingMode.Down, 0.9f, Attack.Charged, 12);
			Later(p, 12, () => { if (p.HeldItem.type == Type) Swing(p, aim, SwingMode.Up, 0.9f, Attack.Charged, 12); });
		}
		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			for (int i = -1; i <= 1; i++) Bolt(p, p.MountedCenter + aim * 20f, aim.RotatedBy(i * 0.16f) * 17f, 0.8f, Attack.Skill, Element, Look.Crescent, Fly.Straight, pierce: 3, strong: true);
			int count = C(p, 1) ? 3 : 2;
			for (int i = 0; i < count; i++) Later(p, 60 + i * 120, () => {
				Mana(p, 25);
				s.clock[2] = 360;
				Sound(SoundID.Item29 with { Volume = 0.4f }, p.Center);
			});
			Sound(SoundID.Item122, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Blast(p, p.Center, 7f, 2.0f, Attack.Burst, Element, 4f);
			Summon<GuardianThunder>(p, p.Center, Vector2.Zero, 0f, Attack.Burst);
			Sound(SoundID.Item122, p.Center);
		}

		public override void HoldArm(Player p, ArmState s) {
			if (s.clock[2] > 0) p.manaRegenBonus += 30;
		}
	}
}
