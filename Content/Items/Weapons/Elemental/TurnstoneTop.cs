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
	/// <summary>Stone spear with a spinning top on the end, for someone smaller than her courage.</summary>
	public class TurnstoneTop : ElementalArm
	{
		public override Element Element => Element.Stone;
		public override Grip Grip => Grip.Spear;
		public override ArmStyle Style => ArmStyle.Caller;
		protected override int Speed => 20;
		protected override float SkillCooldown => 14f;
		protected override float BurstCooldown => 17f;
		public override int Combo => 5;
		protected override int ChargedMana => 8;
		protected override float ChargedTime => 1.3f;

		public override int Stars => 4;

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			Summon<DrillTop>(p, p.Center + aim * 30f, Vector2.Zero, 0f, Attack.Skill);
			Sound(SoundID.Item22, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Blast(p, p.Center, 9f, 2.6f, Attack.Burst, Element, 8f);
			(Find<DrillTop>(p) ?? Summon<DrillTop>(p, p.Center, Vector2.Zero, 0f, Attack.Skill)).wild = true;
			Sound(SoundID.Item88, p.Center);
		}

		public override void HoldArm(Player p, ArmState s) {
			if (s.clock[1] > 0) E(p).element[(int)Element.Stone] += 0.15f;
		}

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			ArmState s = S(p);
			if (shot.kind == Attack.Skill) m.SourceDamage.Flat += p.statDefense * 0.6f;
		}

		public override void AnyReaction(Player p, ArmState s, Reaction r, Element with, NPC target) {
			if (r == Reaction.Crystallize) s.clock[1] = 600;
		}
	}
}
