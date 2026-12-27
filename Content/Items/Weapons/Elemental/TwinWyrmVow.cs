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
	/// <summary>Fire sword with two hearts: a white dragon for the crowd, a dark one for whoever is left.</summary>
	public class TwinWyrmVow : ElementalArm
	{
		public override Element Element => Element.Fire;
		public override Grip Grip => Grip.Sword;
		public override ArmStyle Style => ArmStyle.Finisher;
		protected override int Speed => 18;
		protected override float SkillCooldown => 10f;
		protected override float BurstCooldown => 18f;
		public override int Combo => 4;

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			Swing(p, aim, SwingMode.Spin, 1.5f, Attack.Charged, reach: 1.1f);
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			s.charges = down ? 1 : 0;
			Mana(p, 15);
			if (down) for (int i = 0; i < 3; i++) Later(p, 1 + i * 7, () => Blast(p, p.MountedCenter + aim * 60f, 4f, 0.75f, Attack.Skill, Element, 2f));
			else Blast(p, p.Center, 6f, 1.6f, Attack.Skill, Element, 4f);
			Sound(SoundID.Item34, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			for (int i = 0; i < 3; i++) Later(p, 4 + i * 9, () => Blast(p, p.Center, 8f, 0.9f, Attack.Burst, Element, 3f));
			Summon<TwinWyrm>(p, p.Center, Vector2.Zero, 0f, Attack.Burst).dark = s.charges == 1;
			Sound(SoundID.Roar with { Volume = 0.5f, Pitch = 0.5f }, p.Center);
		}

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			ArmState s = S(p);
			if (shot.kind != Attack.Burst) return;
			if (C(p, 4)) m.SourceDamage += 0.25f;
			if (C(p, 6)) m.ArmorPenetration += target.defense * 0.5f;
		}

		public override (int now, int max) Gauge(Player p, ArmState s) => (s.charges + 1, 2);
	}
}
