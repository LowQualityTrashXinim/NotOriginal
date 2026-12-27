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
	/// <summary>Water greatsword, or the largest spanner in the workshop. Everything it builds leaks.</summary>
	public class TinkerersSpanner : ElementalArm
	{
		public override Element Element => Element.Water;
		public override Grip Grip => Grip.Greatsword;
		public override ArmStyle Style => ArmStyle.Reactor;
		protected override int Speed => 30;
		protected override float SkillCooldown => 10f;
		protected override float BurstCooldown => 16f;
		public override int Combo => 4;
		protected override int ChargedMana => 12;
		protected override float ChargedTime => 1.3f;

		public override int Stars => 4;

		public override Light Light => Light.Moon;

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			Swing(p, aim, SwingMode.Thrust, 1.0f, Attack.Skill, 16, 1.3f, Element, true);
			p.velocity = aim * 15f;
			Later(p, 14, () => Blast(p, p.Center, 5f, 1.6f, Attack.Skill, Element, 5f));
			Sound(SoundID.Item1, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Summon<CoolingPump>(p, Cursor(p, 30f), Vector2.Zero, 0f, Attack.Burst);
			Sound(SoundID.Item22, p.Center);
		}

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			ArmState s = S(p);
			if (shot.kind == Attack.Burst) m.SourceDamage += 0.001f * E(p).mastery;
		}
	}
}
