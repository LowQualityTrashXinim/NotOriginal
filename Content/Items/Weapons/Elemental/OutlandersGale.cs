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
	/// <summary>Wind sword of someone who fell from the sky, and was taught to walk by the first wind that found them.</summary>
	public class OutlandersGale : ElementalArm
	{
		public override Element Element => Element.Wind;
		public override Grip Grip => Grip.Sword;
		public override ArmStyle Style => ArmStyle.Caller;
		protected override int Speed => 17;
		protected override float SkillCooldown => 8f;
		protected override float BurstCooldown => 16f;

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			Swing(p, aim, SwingMode.Down, 0.9f, Attack.Charged, 12);
			Later(p, 12, () => { if (p.HeldItem.type == Type) Swing(p, aim, SwingMode.Up, 0.9f, Attack.Charged, 12); });
		}
		protected override void Normal(Player p, ArmState s, Vector2 aim, int step) {
			base.Normal(p, s, aim, step);
			if (step == Combo - 1) Bolt(p, p.MountedCenter + aim * 20f, aim * 16f, 0.6f, Attack.Normal, Element, Look.Crescent, Fly.Straight, pierce: 3);
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			for (int i = 0; i < 5; i++) Later(p, i * 8, () => {
				if (C(p, 1)) Pull(p.Center + Aim(p) * 50f, 14f, 9f);
				Blast(p, p.Center + Aim(p) * 50f, 4f, 0.35f, Attack.Skill, Element, 0f);
			});
			Later(p, 44, () => {
				Blast(p, p.Center + Aim(p) * 60f, 6f, 2f, Attack.Skill, Element, 10f);
				Sound(SoundID.Item66, p.Center);
			});
			s.clock[1] = 44;
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Summon<WanderingTornado>(p, p.Center, Vector2.Zero, 0f, Attack.Burst);
			if (C(p, 2)) Mana(p, 60);
			Sound(SoundID.Item66, p.Center);
		}

		public override void HoldArm(Player p, ArmState s) {
			if (s.clock[1] > 0 && C(p, 4)) p.endurance += 0.25f;
		}
	}
}
