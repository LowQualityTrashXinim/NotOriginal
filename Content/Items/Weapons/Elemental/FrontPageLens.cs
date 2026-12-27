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
	/// <summary>Ice tome of a reporter. The truth is cold, and so is the flash.</summary>
	public class FrontPageLens : ElementalArm
	{
		public override Element Element => Element.Ice;
		public override Grip Grip => Grip.Tome;
		public override ArmStyle Style => ArmStyle.Mender;
		protected override int Speed => 22;
		protected override float SkillCooldown => 12f;
		protected override float BurstCooldown => 18f;
		public override int Combo => 3;
		protected override int ChargedMana => 10;
		protected override float ChargedTime => 1.4f;

		public override int Stars => 4;

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			Vector2 at = Cursor(p, 40f);
			Later(p, 10, () => Blast(p, at, 5f, 1.8f, Attack.Charged, Element, 5f));
		}

		protected override void Normal(Player p, ArmState s, Vector2 aim, int step) {
			Bolt(p, p.MountedCenter + aim * 16f, aim * 11f, step == Combo - 1 ? 1.3f : 1f, Attack.Normal, Element, Look.Icicle, Fly.Homing);
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			Vector2 at = Cursor(p, 40f);
			Blast(p, at, 5f, 1.4f, Attack.Skill, Element, 4f);
			foreach (NPC n in Near(at, 5f)) {
				NPC target = n;
				for (int i = 1; i <= 4; i++) Later(p, i * 90, () => { if (target.active) Blast(p, target.Center, 1.5f, 0.4f, Attack.Skill, Element, 0f); });
			}
			Sound(SoundID.Camera, at);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Summon<PressFlash>(p, Cursor(p, 30f), Vector2.Zero, 0f, Attack.Burst);
			E(p).Heal(p.statLifeMax2 * 0.1f);
			Sound(SoundID.Camera, p.Center);
		}
	}
}
