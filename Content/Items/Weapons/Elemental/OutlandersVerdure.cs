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
	/// <summary>Grass sword of someone who once walked through the same dream until it ended.</summary>
	public class OutlandersVerdure : ElementalArm
	{
		public override Element Element => Element.Grass;
		public override Grip Grip => Grip.Sword;
		public override ArmStyle Style => ArmStyle.Reactor;
		protected override int Speed => 18;
		protected override float SkillCooldown => 9f;
		protected override float BurstCooldown => 18f;

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			Swing(p, aim, SwingMode.Down, 0.9f, Attack.Charged, 12);
			Later(p, 12, () => { if (p.HeldItem.type == Type) Swing(p, aim, SwingMode.Up, 0.9f, Attack.Charged, 12); });
		}
		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			Blast(p, p.Center + aim * 60f, 6f, 2.3f, Attack.Skill, Element, 4f);
			if (C(p, 1) && s.time <= 0) {
				s.time = 60;
				Mana(p, 25);
			}
			if (C(p, 4)) s.clock[4] = 480;
			Sound(SoundID.Item71, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Summon<LeaLotus>(p, Cursor(p, 24f), Vector2.Zero, 0f, Attack.Burst);
			Sound(SoundID.Item29, p.Center);
		}

		public override void HoldArm(Player p, ArmState s) {
			if (s.clock[4] > 0) foreach (Reaction r in new[] { Reaction.Bloom, Reaction.Burning, Reaction.Quicken, Reaction.Hyperbloom, Reaction.Burgeon, Reaction.Aggravate, Reaction.Spread }) E(p).reaction[(int)r] += 0.35f;
		}
	}
}
