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
	/// <summary>Lightning greatsword of a merchant. Healing is available, at a price.</summary>
	public class HagglersHammer : ElementalArm
	{
		public override Element Element => Element.Lightning;
		public override Grip Grip => Grip.Greatsword;
		public override ArmStyle Style => ArmStyle.Mender;
		protected override int Speed => 30;
		protected override float SkillCooldown => 9f;
		protected override float BurstCooldown => 18f;
		public override int Combo => 4;
		protected override int ChargedMana => 12;
		protected override float ChargedTime => 1.3f;

		public override int Stars => 4;

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			Bolt(p, p.MountedCenter + aim * 20f, aim * 16f, 1.5f, Attack.Skill, Element, Look.Splash, Fly.Straight, strong: true);
			for (int i = -1; i <= 1; i += 2) Bolt(p, p.MountedCenter + aim * 20f, aim.RotatedBy(i * 0.6f) * 11f, 0.45f, Attack.Skill, Element, Look.Spike, Fly.Homing);
			Sound(SoundID.Item12, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Summon<WishLamp>(p, p.Center, Vector2.Zero, 0f, Attack.Burst);
			Sound(SoundID.Item29, p.Center);
		}

		public override void AnyReaction(Player p, ArmState s, Reaction r, Element with, NPC target) {
			if (r is not (Reaction.Overload or Reaction.Superconduct or Reaction.Electrocharge or Reaction.Quicken or Reaction.Aggravate or Reaction.Hyperbloom) || s.clock[1] > 0) return;
			s.clock[1] = 180;
			Cut(ref s.skill, 1f);
		}
	}
}
