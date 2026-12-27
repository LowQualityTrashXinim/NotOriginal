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
	/// <summary>Water sword of a merchant's son who would rather be in a novel.</summary>
	public class BookshopRapier : ElementalArm
	{
		public override Element Element => Element.Water;
		public override Grip Grip => Grip.Sword;
		public override ArmStyle Style => ArmStyle.Caller;
		protected override int Speed => 17;
		protected override float SkillCooldown => 14f;
		protected override float BurstCooldown => 17f;
		public override int Combo => 5;
		protected override int ChargedMana => 8;
		protected override float ChargedTime => 1.3f;

		public override int Stars => 4;

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			Blast(p, p.Center + aim * 50f, 5f, 1.2f, Attack.Skill, Element, 4f);
			Later(p, 10, () => Blast(p, p.Center + aim * 50f, 5f, 1.5f, Attack.Skill, Element, 4f));
			E(p).Heal(p.statLifeMax2 * 0.05f);
			s.clock[1] = 720;
			Sound(SoundID.Item84, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Summon<RainLeaves>(p, p.Center, Vector2.Zero, 0f, Attack.Burst);
			Sound(SoundID.Item29, p.Center);
		}

		public override void HoldArm(Player p, ArmState s) {
			if (s.clock[1] > 0) p.endurance += 0.12f;
		}
	}
}
