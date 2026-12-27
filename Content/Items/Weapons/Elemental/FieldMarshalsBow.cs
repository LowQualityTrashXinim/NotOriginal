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
	/// <summary>Stone bow of a general who leads from the front, ears up.</summary>
	public class FieldMarshalsBow : ElementalArm
	{
		public override Element Element => Element.Stone;
		public override Grip Grip => Grip.Bow;
		public override ArmStyle Style => ArmStyle.Guardian;
		protected override int Speed => 18;
		protected override float SkillCooldown => 11f;
		protected override float BurstCooldown => 17f;
		public override int Combo => 4;
		protected override int ChargedMana => 8;
		protected override float ChargedTime => 2.0f;

		public override int Stars => 4;

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			Blast(p, p.Center, 5f, 1.4f, Attack.Skill, Element, 4f);
			Summon<WarStandard>(p, p.Center, Vector2.Zero, 0f, Attack.Skill);
			Sound(SoundID.Item88, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			s.stance = 480;
			Blast(p, p.Center, 6f, 1.2f, Attack.Burst, Element, 4f);
			Sound(SoundID.Item88, p.Center);
		}

		public override void HoldArm(Player p, ArmState s) {
			if (s.stance <= 0) return;
			p.statDefense += p.statDefense / 5;
			if (s.stance % 60 != 0 || !Mine(p)) return;
			var near = Near(p.Center, 28f);
			if (near.Count > 0) Blast(p, near[0].Center, 4f, 0.6f, Attack.Burst, Element, 3f);
		}

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			ArmState s = S(p);
			if (shot.kind == Attack.Skill) m.SourceDamage.Flat += p.statDefense;
			else if (shot.kind == Attack.Burst) m.SourceDamage.Flat += p.statDefense * 0.6f;
		}
	}
}
