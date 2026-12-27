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
	/// <summary>Ice sword of a student who does her best work asleep.</summary>
	public class StargazersDrowse : ElementalArm
	{
		public override Element Element => Element.Ice;
		public override Grip Grip => Grip.Sword;
		public override ArmStyle Style => ArmStyle.Guardian;
		protected override int Speed => 18;
		protected override float SkillCooldown => 12f;
		protected override float BurstCooldown => 14f;
		public override int Combo => 5;
		protected override int ChargedMana => 8;
		protected override float ChargedTime => 1.3f;

		public override int Stars => 4;

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			Blast(p, p.Center, 5f, 1.1f, Attack.Skill, Element, 4f);
			E(p).Shield(p.statLifeMax2 * 16 / 100, 720);
			Lit(p, s);
			Sound(SoundID.Item28, p.Center);
		}

		void Lit(Player p, ArmState s) {
			if (++s.stacks < 4) return;
			s.stacks = 0;
			for (int i = 0; i < 4; i++) { int k = i; Later(p, k * 5, () => Bolt(p, p.Center - Vector2.UnitY * 30f, new Vector2((k - 1.5f) * 4f, -8f), 0.4f, Attack.Skill, Element, Look.Spike, Fly.Homing, strong: true).Projectile.tileCollide = false); }
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Summon<SlumberStar>(p, p.Center, Vector2.Zero, 0f, Attack.Burst);
			Sound(SoundID.Item29, p.Center);
		}

		public override void HoldArm(Player p, ArmState s) {
			if (s.time > 0) return;
			s.time = 90;
			if (E(p).shield > 0) Lit(p, s);
			if (Find<SlumberStar>(p) != null) Lit(p, s);
		}

		public override (int now, int max) Gauge(Player p, ArmState s) => (s.stacks, 4);
	}
}
