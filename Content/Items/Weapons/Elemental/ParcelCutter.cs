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
	/// <summary>Grass sword of a courier: signed, sealed, and through the window.</summary>
	public class ParcelCutter : ElementalArm
	{
		public override Element Element => Element.Grass;
		public override Grip Grip => Grip.Sword;
		public override ArmStyle Style => ArmStyle.Guardian;
		protected override int Speed => 17;
		protected override float SkillCooldown => 10f;
		protected override float BurstCooldown => 15f;
		public override int Combo => 5;
		protected override int ChargedMana => 8;
		protected override float ChargedTime => 1.3f;

		public override int Stars => 4;

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			p.velocity = aim * 17f;
			p.SetImmuneTimeForAllTypes(14);
			Swing(p, aim, SwingMode.Thrust, 1.6f, Attack.Skill, 16, 1.2f, Element, true);
			E(p).Shield(p.statLifeMax2 * 15 / 100, 720);
			Sound(SoundID.Item24, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Vector2 at = Cursor(p, 40f);
			Blast(p, at, 6f, 2.2f, Attack.Burst, Element, 4f);
			for (int i = 0; i < 6; i++) {
				Vector2 to = at + (i * MathHelper.TwoPi / 6f).ToRotationVector2() * Main.rand.NextFloat(50f, 100f);
				for (int k = 0; k < 8; k++) Dust.NewDustPerfect(Vector2.Lerp(at, to, k / 8f), DustID.JungleGrass).noGravity = true;
				Later(p, 60 + i * 4, () => Blast(p, to, 3f, 0.5f, Attack.Burst, Element, 2f));
			}
			Sound(SoundID.Item14, at);
		}

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			ArmState s = S(p);
			if (shot.kind == Attack.Skill) m.SourceDamage += Math.Min(0.2f, 0.0004f * (p.statLifeMax2 - 100));
		}
	}
}
