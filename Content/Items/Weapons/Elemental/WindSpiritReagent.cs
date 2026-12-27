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
	/// <summary>Wind tome of an alchemist who whispers to it, and writes down what it says.</summary>
	public class WindSpiritReagent : ElementalArm
	{
		public override Element Element => Element.Wind;
		public override Grip Grip => Grip.Tome;
		public override ArmStyle Style => ArmStyle.Reactor;
		protected override int Speed => 23;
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
			Bolt(p, p.MountedCenter + aim * 16f, aim * 11f, step == Combo - 1 ? 1.3f : 1f, Attack.Normal, Element, Look.Crescent, Fly.Homing);
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			Vector2 at = Cursor(p, 40f);
			Pull(at, 13f, 11f);
			Blast(p, at, 6f, 1.8f, Attack.Skill, Element, 0f);
			Sound(SoundID.Item66, at);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Summon<GustJar>(p, Cursor(p, 30f), Vector2.Zero, 0f, Attack.Burst);
			Sound(SoundID.Item107, p.Center);
		}

		public override void AnyReaction(Player p, ArmState s, Reaction r, Element with, NPC target) {
			if (r == Reaction.Swirl) E(p).Inspire(80f, 8f);
		}
	}
}
