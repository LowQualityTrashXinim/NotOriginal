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
	/// <summary>Wind sword of an assistant who is always exactly where you aren't looking.</summary>
	public class VanishingAct : ElementalArm
	{
		public override Element Element => Element.Wind;
		public override Grip Grip => Grip.Sword;
		public override ArmStyle Style => ArmStyle.Duelist;
		protected override int Speed => 17;
		protected override float SkillCooldown => 10f;
		protected override float BurstCooldown => 16f;
		public override int Combo => 5;
		protected override int ChargedMana => 8;
		protected override float ChargedTime => 1.3f;

		public override int Stars => 4;

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			p.velocity = aim * 22f;
			p.SetImmuneTimeForAllTypes(20);
			Swing(p, aim, SwingMode.Thrust, 1.9f, Attack.Skill, 16, 1.3f, Element, true);
			if (s.clock[1] <= 0) {
				s.clock[1] = 1080;
				E(p).Heal(p.statLifeMax2 * 0.1f);
			}
			for (int i = 0; i < 14; i++) Dust.NewDustPerfect(p.Center + Main.rand.NextVector2Circular(16f, 24f), DustID.Smoke).noGravity = true;
			Sound(SoundID.Item8, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Blast(p, p.Center, 6f, 1.5f, Attack.Burst, Element, 4f);
			Summon<CuriousBox>(p, p.Center + new Vector2(p.direction * 60f, -10f), Vector2.Zero, 0f, Attack.Burst);
			Sound(SoundID.Item8, p.Center);
		}

		public override void HoldArm(Player p, ArmState s) {
			int mask = 0;
			for (int i = 0; i < 10; i++) if (p.inventory[i].ModItem is ElementalArm { Element: not Element.None } a) mask |= 1 << (int)a.Element;
			p.GetDamage(DamageClass.Generic) += 0.03f * Math.Min(4, System.Numerics.BitOperations.PopCount((uint)mask));
		}
	}
}
