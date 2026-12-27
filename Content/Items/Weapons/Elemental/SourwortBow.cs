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
	/// <summary>Ice bow of a barkeeper who hates drinks, and makes very good ones.</summary>
	public class SourwortBow : ElementalArm
	{
		public override Element Element => Element.Ice;
		public override Grip Grip => Grip.Bow;
		public override ArmStyle Style => ArmStyle.Mender;
		protected override int Speed => 18;
		protected override float SkillCooldown => 9f;
		protected override float BurstCooldown => 18f;
		public override int Combo => 4;
		protected override int ChargedMana => 8;
		protected override float ChargedTime => 2.0f;

		public override int Stars => 4;

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			for (int i = -1; i <= 1; i++) Bolt(p, p.MountedCenter + aim * 20f, aim.RotatedBy(i * 0.3f) * 12f, 0.6f, Attack.Skill, Element, Look.Crescent, Fly.Homing, strong: true);
			E(p).Shield(p.statLifeMax2 * 9 / 100, 480);
			Sound(SoundID.Item28, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Vector2 at = Cursor(p, 24f);
			Blast(p, at, 6f, 1.6f, Attack.Burst, Element, 4f);
			Summon<DrizzleKeg>(p, at, Vector2.Zero, 0f, Attack.Burst);
			Sound(SoundID.Item107, at);
		}

		public override void HoldArm(Player p, ArmState s) {
			if (E(p).shield > 0) p.moveSpeed += 0.1f;
		}
	}
}
