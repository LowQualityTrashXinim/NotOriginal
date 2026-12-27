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
	/// <summary>Grass bow of a ranger in training. She has got very good at it.</summary>
	public class TraineeRangersBow : ElementalArm
	{
		public override Element Element => Element.Grass;
		public override Grip Grip => Grip.Bow;
		public override ArmStyle Style => ArmStyle.Reactor;
		protected override int Speed => 18;
		protected override float SkillCooldown => 12f;
		protected override float BurstCooldown => 15f;
		public override int Combo => 4;
		protected override int ChargedMana => 8;
		protected override float ChargedTime => 2.0f;

		public override int Stars => 4;

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			Vector2 way = aim;
			ArmBolt b = Bolt(p, p.MountedCenter + aim * 20f, aim * 16f, 1.4f, Attack.Skill, Element, Look.Leaf, Fly.Straight, pierce: -1, strong: true);
			b.Projectile.scale = 2f;
			b.Projectile.timeLeft = 26;
			b.onEnd = at => {
				ArmBolt back = Bolt(p, at, (p.Center - at).SafeNormalize(-way) * 16f, 1.4f, Attack.Skill, Element, Look.Leaf, Fly.Straight, pierce: -1, strong: true);
				back.Projectile.scale = 2f;
				back.Projectile.timeLeft = 34;
				back.Projectile.tileCollide = false;
			};
			Sound(SoundID.Item1, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Vector2 at = Cursor(p, 30f);
			Blast(p, at, 6f, 1.8f, Attack.Burst, Element, 4f);
			Summon<SproutPod>(p, at, Vector2.Zero, 0f, Attack.Burst);
			Sound(SoundID.Item29, at);
		}

		public override void AnyReaction(Player p, ArmState s, Reaction r, Element with, NPC target) {
			if (r is not (Reaction.Burning or Reaction.Bloom or Reaction.Quicken) || s.clock[1] > 0) return;
			s.clock[1] = 180;
			for (int i = 1; i <= 3; i++) Later(p, i * 60, () => { if (target.active) Blast(p, target.Center, 2f, 0.4f, Attack.Skill, Element, 0f); });
		}
	}
}
