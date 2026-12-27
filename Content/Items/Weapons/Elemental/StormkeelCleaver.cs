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
	/// <summary>Lightning greatsword of a captain who once fought the sea, and won on points.</summary>
	public class StormkeelCleaver : ElementalArm
	{
		public override Element Element => Element.Lightning;
		public override Grip Grip => Grip.Greatsword;
		public override ArmStyle Style => ArmStyle.Guardian;
		protected override int Speed => 32;
		protected override float SkillCooldown => 8f;
		protected override float BurstCooldown => 18f;
		public override int Combo => 4;
		protected override int ChargedMana => 12;
		protected override float ChargedTime => 1.3f;

		public override int Stars => 4;

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			E(p).Shield(p.statLifeMax2 * 12 / 100, 60);
			s.count[1] = 0;
			s.clock[2] = 45;
			Later(p, 45, () => {
				Blast(p, p.Center + aim * 40f, 6f, 2f + 1.2f * Math.Min(2, s.count[1]), Attack.Skill, Element, 9f);
				Sound(SoundID.Item122, p.Center);
			});
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Blast(p, p.Center, 7f, 2.0f, Attack.Burst, Element, 6f);
			Summon<StormMantle>(p, p.Center, Vector2.Zero, 0f, Attack.Burst);
			Sound(SoundID.Item122, p.Center);
		}

		public override void OnAbsorb(Player p, ArmState s, int damage) {
			if (s.clock[2] > 0) s.count[1]++;
		}

		public override void OnHurt(Player p, ArmState s, Player.HurtInfo info) {
			if (s.clock[2] > 0) s.count[1]++;
		}
	}
}
