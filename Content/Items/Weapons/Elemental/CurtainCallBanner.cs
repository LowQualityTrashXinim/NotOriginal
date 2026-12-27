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
	/// <summary>Stone spear with an opera banner on it. The hero always enters last.</summary>
	public class CurtainCallBanner : ElementalArm
	{
		public override Element Element => Element.Stone;
		public override Grip Grip => Grip.Spear;
		public override ArmStyle Style => ArmStyle.Guardian;
		protected override int Speed => 19;
		protected override float SkillCooldown => 10f;
		protected override float BurstCooldown => 18f;
		public override int Combo => 5;
		protected override int ChargedMana => 8;
		protected override float ChargedTime => 1.3f;

		public override int Stars => 4;

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			E(p).Shield(p.statLifeMax2 * 10 / 100, 60);
			s.count[1] = 0;
			Later(p, 45, () => {
				Blast(p, p.Center, 6f, s.count[1] > 0 ? 2.7f : 1.8f, Attack.Skill, Element, 7f);
				Sound(SoundID.Item88, p.Center);
			});
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Blast(p, p.Center, 8f, 2.1f, Attack.Burst, Element, 4f);
			Summon<OperaFlag>(p, p.Center, Vector2.Zero, 0f, Attack.Burst);
			Sound(SoundID.Item88, p.Center);
		}

		public override void OnAbsorb(Player p, ArmState s, int damage) => s.count[1] = 1;
		public override void OnHurt(Player p, ArmState s, Player.HurtInfo info) => s.count[1] = 1;

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			ArmState s = S(p);
			if (shot.kind == Attack.Skill) m.SourceDamage.Flat += p.statDefense;
		}
	}
}
