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
	/// <summary>Stone tome of the richest woman in the harbor. She counts in jade.</summary>
	public class TycoonsAbacus : ElementalArm
	{
		public override Element Element => Element.Stone;
		public override Grip Grip => Grip.Tome;
		public override ArmStyle Style => ArmStyle.Finisher;
		protected override int Speed => 22;
		protected override float SkillCooldown => 12f;
		protected override float BurstCooldown => 14f;
		public override int Combo => 3;
		protected override int ChargedMana => 10;
		protected override float ChargedTime => 1.4f;

		public override int Stars => 4;

		protected override void Normal(Player p, ArmState s, Vector2 aim, int step) {
			Bolt(p, p.MountedCenter + aim * 16f, aim * 11f, step == Combo - 1 ? 1.3f : 1f, Attack.Normal, Element, Look.Spike, Fly.Homing);
		}

		protected override bool FreeCharge(Player p, ArmState s) => s.stacks > 0;

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			Vector2 at = Cursor(p, 40f);
			Later(p, 10, () => Blast(p, at, 5f, 1.8f, Attack.Charged, Element, 5f));
			for (int i = 0; i < s.stacks; i++) Bolt(p, p.Center - Vector2.UnitY * 30f, aim.RotatedBy((i - 1) * 0.5f) * 13f, 0.7f, Attack.Charged, Element, Look.Spike, Fly.Homing);
			s.stacks = 0;
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			Vector2 at = Cursor(p, 14f);
			Blast(p, at, 5f, 1.7f, Attack.Skill, Element, 4f);
			Summon<JadeScreen>(p, at, Vector2.Zero, 0f, Attack.Skill);
			Sound(SoundID.Item29, at);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			JadeScreen screen = Find<JadeScreen>(p);
			Vector2 from = screen?.Projectile.Center ?? p.Center;
			int count = screen != null ? 12 : 6;
			screen?.Projectile.Kill();
			for (int i = 0; i < count; i++) {
				Vector2 start = i % 2 == 0 ? from : p.Center;
				Later(p, i * 3, () => Bolt(p, start, Main.rand.NextVector2CircularEdge(12f, 12f), 0.65f, Attack.Burst, Element, Look.Spike, Fly.Homing, strong: true).Projectile.tileCollide = false);
			}
			Sound(SoundID.Item29, p.Center);
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			ArmState s = S(p);
			if (shot.kind != Attack.Normal || s.time > 0) return;
			s.time = 15;
			s.stacks = Math.Min(3, s.stacks + 1);
		}

		public override (int now, int max) Gauge(Player p, ArmState s) => (s.stacks, 3);
	}
}
