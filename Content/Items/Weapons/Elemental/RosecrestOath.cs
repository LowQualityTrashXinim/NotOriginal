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
	/// <summary>Stone greatsword of a maid who does the dishes, the laundry, and the dragon.</summary>
	public class RosecrestOath : ElementalArm
	{
		public override Element Element => Element.Stone;
		public override Grip Grip => Grip.Greatsword;
		public override ArmStyle Style => ArmStyle.Guardian;
		protected override int Speed => 32;
		protected override float SkillCooldown => 18f;
		protected override float BurstCooldown => 17f;
		public override int Combo => 4;
		protected override int ChargedMana => 12;
		protected override float ChargedTime => 1.3f;

		public override int Stars => 4;

		protected override Element Infusion(Player p, ArmState s) => s.stance > 0 ? Element : Element.None;
		protected override void Normal(Player p, ArmState s, Vector2 aim, int step) {
			if (s.stance <= 0) base.Normal(p, s, aim, step);
			else Swing(p, aim, step % 2 == 0 ? SwingMode.Down : SwingMode.Up, step == Combo - 1 ? 1.4f : 1f, Attack.Normal, reach: 1.25f);
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			Blast(p, p.Center, 5f, 1.3f, Attack.Skill, Element, 4f);
			E(p).Shield(p.statLifeMax2 * 16 / 100 + p.statDefense * 2, 720);
			Sound(SoundID.Item88, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			for (int i = 0; i < 2; i++) Later(p, i * 14, () => Blast(p, p.Center, 8f, 1.3f, Attack.Burst, Element, 5f));
			s.stance = 900;
			Sound(SoundID.Item71, p.Center);
		}

		public override void OnHurt(Player p, ArmState s, Player.HurtInfo info) {
			if (p.statLife < p.statLifeMax2 * 0.3f) s.skill = Math.Min(s.skill, 1);
		}

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			ArmState s = S(p);
			if (s.stance > 0 && shot.kind is Attack.Normal or Attack.Charged) m.SourceDamage.Flat += p.statDefense * 0.6f;
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			ArmState s = S(p);
			if (E(p).shield > 0 && s.time <= 0) {
				s.time = 60;
				E(p).Heal(p.statLifeMax2 * 0.015f);
			}
			if (shot.kind != Attack.Normal || ++s.stacks < 4) return;
			s.stacks = 0;
			Cut(ref s.skill, 1f);
		}
	}
}
