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
	/// <summary>Wind greatsword nearly as large as its owner, who would rather be napping.</summary>
	public class DrowsingLeaf : ElementalArm
	{
		public override Element Element => Element.Wind;
		public override Grip Grip => Grip.Greatsword;
		public override ArmStyle Style => ArmStyle.Mender;
		protected override int Speed => 29;
		protected override float SkillCooldown => 8f;
		protected override float BurstCooldown => 18f;
		public override int Combo => 4;
		protected override int ChargedMana => 12;
		protected override float ChargedTime => 1.3f;

		public override int Stars => 4;

		protected override bool SkillReady(Player p, ArmState s) => s.skill <= 0 || s.stance > 0;

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			if (s.stance > 0) {
				s.stance = 0;
				StanceEnd(p, s);
				return;
			}
			s.skill = Cool(p, SkillCooldown);
			s.stance = 150;
			Sound(SoundID.Item24, p.Center);
		}

		public override void StanceEnd(Player p, ArmState s) {
			Blast(p, p.Center, 5f, 1.8f, Attack.Skill, Element, 7f);
			Sound(SoundID.Item74, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Blast(p, p.Center, 7f, 1.6f, Attack.Burst, Element, 4f);
			E(p).Heal(p.statLifeMax2 * 0.08f);
			Summon<DozingGourd>(p, p.Center, Vector2.Zero, 0f, Attack.Burst);
			Sound(SoundID.Item24, p.Center);
		}

		public override void HoldArm(Player p, ArmState s) {
			if (s.stance <= 0) return;
			p.endurance += 0.25f;
			p.velocity.X = MathHelper.Lerp(p.velocity.X, p.direction * 12f, 0.2f);
			if (s.stance % 18 == 0 && Mine(p)) Blast(p, p.Center, 3f, 0.45f, Attack.Skill, Element, 2f);
		}
	}
}
