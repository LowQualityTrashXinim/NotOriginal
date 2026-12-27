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
	/// <summary>Lightning bow of a princess from a kingdom only she can see.</summary>
	public class NightfeatherBow : ElementalArm
	{
		public override Element Element => Element.Lightning;
		public override Grip Grip => Grip.Bow;
		public override ArmStyle Style => ArmStyle.Caller;
		protected override int Speed => 18;
		protected override float SkillCooldown => 16f;
		protected override float BurstCooldown => 15f;
		public override int Combo => 4;
		protected override int ChargedMana => 8;
		protected override float ChargedTime => 2.0f;

		public override int Stars => 4;

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			Vector2 at = Cursor(p, 24f);
			Blast(p, at, 4f, 1.3f, Attack.Skill, Element, 4f);
			Summon<ThunderMoth>(p, at, Vector2.Zero, 0f, Attack.Skill);
			Sound(SoundID.Item122, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			p.velocity = aim * 20f;
			p.SetImmuneTimeForAllTypes(90);
			s.clock[2] = 90;
			for (int i = 0; i < 3; i++) Later(p, 10 + i * 30, () => Blast(p, p.Center, 5f, 0.9f, Attack.Burst, Element, 3f));
			Summon<ThunderMoth>(p, p.Center, Vector2.Zero, 0f, Attack.Skill);
			Sound(SoundID.Item103, p.Center);
		}

		public override void HoldArm(Player p, ArmState s) {
			if (s.clock[2] <= 0) return;
			p.moveSpeed += 1f;
			p.maxRunSpeed += 6f;
			p.accRunSpeed += 6f;
		}

		public override void AnyReaction(Player p, ArmState s, Reaction r, Element with, NPC target) {
			if (r is not (Reaction.Overload or Reaction.Superconduct or Reaction.Electrocharge or Reaction.Quicken or Reaction.Aggravate or Reaction.Hyperbloom) || s.clock[1] > 0 || Find<ThunderMoth>(p) == null) return;
			s.clock[1] = 30;
			Blast(p, target.Center, 2f, 0.8f, Attack.Skill, Element, 1f);
		}
	}
}
