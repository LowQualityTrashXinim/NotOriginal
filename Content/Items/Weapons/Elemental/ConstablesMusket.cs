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
	/// <summary>Fire spear with a barrel in it, for a patrol captain who likes her enemies loud.</summary>
	public class ConstablesMusket : ElementalArm
	{
		public override Element Element => Element.Fire;
		public override Grip Grip => Grip.Spear;
		public override ArmStyle Style => ArmStyle.Mender;
		protected override int Speed => 20;
		protected override float SkillCooldown => 14f;
		protected override float BurstCooldown => 16f;
		public override int Combo => 5;
		protected override int ChargedMana => 8;
		protected override float ChargedTime => 1.3f;

		public override int Stars => 4;

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			bool loud = s.clock[1] > 0;
			s.clock[1] = 0;
			Bolt(p, p.MountedCenter + aim * 20f, aim * 22f, 1.7f, Attack.Skill, Element, Look.Spike, Fly.Straight, loud ? 5f : 0f, 2f, pierce: loud ? 1 : 4, strong: true);
			p.GetModPlayer<Common.Players.StylePlayer>().Mend(p.statLifeMax2 * 0.14f, 10f);
			Sound(SoundID.Item40, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Vector2 at = Cursor(p, 40f);
			Blast(p, at, 6f, 2.4f, Attack.Burst, Element, 4f);
			for (int i = 0; i < 6; i++) { int k = i; Later(p, 14 + k * 5, () => Blast(p, at + (k * MathHelper.TwoPi / 6f).ToRotationVector2() * 70f, 3f, 0.4f, Attack.Burst, Element, 1f)); }
			Sound(SoundID.Item62, at);
		}

		public override void AnyReaction(Player p, ArmState s, Reaction r, Element with, NPC target) {
			if (r != Reaction.Overload) return;
			s.clock[1] = 600;
			Weaken(target, Element.Fire, 360);
		}
	}
}
