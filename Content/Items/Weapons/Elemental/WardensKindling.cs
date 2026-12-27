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
	/// <summary>Fire spear of a housekeeper who keeps everyone in one piece.</summary>
	public class WardensKindling : ElementalArm
	{
		public override Element Element => Element.Fire;
		public override Grip Grip => Grip.Spear;
		public override ArmStyle Style => ArmStyle.Guardian;
		protected override int Speed => 19;
		protected override float SkillCooldown => 14f;
		protected override float BurstCooldown => 17f;
		public override int Combo => 5;
		protected override int ChargedMana => 8;
		protected override float ChargedTime => 1.3f;

		public override int Stars => 4;

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			p.velocity = aim * 9f;
			p.SetImmuneTimeForAllTypes(8);
			Swing(p, aim, SwingMode.Thrust, 1.4f, Attack.Skill, 16, 1.2f, Element, true);
			E(p).Shield(p.statLifeMax2 * 14 / 100, 720);
			Sound(SoundID.Item74, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Blast(p, p.Center, 7f, 2.2f, Attack.Burst, Element, 4f);
			s.stance = 900;
			Sound(SoundID.Item74, p.Center);
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			ArmState s = S(p);
			if (shot.kind != Attack.Normal || s.stance <= 0 || s.time > 0) return;
			s.time = 60;
			Blast(p, target.Center, 3f, 0.6f, Attack.Burst, Element, 1f);
			E(p).Shield(p.statLifeMax2 * 3 / 100, 480);
		}

		public override void HoldArm(Player p, ArmState s) {
			if (E(p).shield > 0) p.GetDamage(DamageClass.Generic) += 0.1f;
		}
	}
}
