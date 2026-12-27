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
	/// <summary>Ice sword of a captain with one eye covered and both open.</summary>
	public class FrostbittenSaber : ElementalArm
	{
		public override Element Element => Element.Ice;
		public override Grip Grip => Grip.Sword;
		public override ArmStyle Style => ArmStyle.Duelist;
		protected override int Speed => 18;
		protected override float SkillCooldown => 6f;
		protected override float BurstCooldown => 14f;
		public override int Combo => 5;
		protected override int ChargedMana => 8;
		protected override float ChargedTime => 1.3f;

		public override int Stars => 4;

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			Blast(p, p.Center + aim * 60f, 5f, 1.9f, Attack.Skill, Element, 4f);
			E(p).Heal(p.statLifeMax2 * 0.02f * Math.Min(3, Near(p.Center + aim * 60f, 5f).Count));
			Sound(SoundID.Item28, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			for (int i = 0; i < 3; i++) Summon<IcicleWaltz>(p, p.Center, Vector2.Zero, 0.5f, Attack.Burst, one: false).turn = i * MathHelper.TwoPi / 3f;
			Sound(SoundID.Item30, p.Center);
		}

		public override void AnyReaction(Player p, ArmState s, Reaction r, Element with, NPC target) {
			if (r == Reaction.Freeze) Mana(p, 8);
		}
	}
}
