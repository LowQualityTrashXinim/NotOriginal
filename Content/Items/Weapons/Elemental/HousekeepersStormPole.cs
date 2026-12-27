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
	/// <summary>Lightning spear, or a very serious mop: a shield, a brass helper, and a clean sweep.</summary>
	public class HousekeepersStormPole : ElementalArm
	{
		public override Element Element => Element.Lightning;
		public override Grip Grip => Grip.Spear;
		public override ArmStyle Style => ArmStyle.Guardian;
		protected override int Speed => 20;
		protected override float SkillCooldown => 16f;
		protected override float BurstCooldown => 18f;
		public override int Combo => 4;
		protected override int ChargedMana => 10;

		public override Light Light => Light.Moon;

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			Swing(p, aim, SwingMode.Spin, 1.4f, Attack.Charged, reach: 1.1f);
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			Blast(p, p.Center, 6f, 1.3f, Attack.Skill, Element, 4f);
			E(p).Shield(p.statLifeMax2 * 16 / 100, 1200);
			Summon<DusterDrone>(p, p.Center, Vector2.Zero, 0f, Attack.Skill);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Vector2 at = Cursor(p, 40f);
			Blast(p, at, 8f, 3f, Attack.Burst, Element, 5f);
			E(p).Inspire(80f, 20f);
			Find<DusterDrone>(p)?.Recall(at);
			Sound(SoundID.Item122, at);
			if (!C(p, 2)) return;
			E(p).Shield(p.statLifeMax2 * 12 / 100, 1200);
			Later(p, 60, () => Blast(p, at, 6f, 1.6f, Attack.Burst, Element, 3f));
		}

		public override void AnyReaction(Player p, ArmState s, Reaction r, Element with, NPC target) {
			if (!E(p).blessed) return;
			if (C(p, 4) && s.clock[4] <= 0) {
				s.clock[4] = 240;
				Mana(p, 20);
			}
			if (!C(p, 6) || s.clock[6] > 0 || Find<DusterDrone>(p) == null) return;
			s.clock[6] = 210;
			Blast(p, target.Center, 5f, 1.1f, Attack.Skill, Element, 2f);
		}
	}
}
