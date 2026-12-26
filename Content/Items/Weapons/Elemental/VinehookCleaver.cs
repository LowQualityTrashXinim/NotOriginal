using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using NotOriginal.Content.Buffs.Elements;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	/// <summary>Grass greatsword on a rope: swings around its prey, then ends the hunt with one great shot.</summary>
	public class VinehookCleaver : ElementalArm
	{
		public override Element Element => Element.Grass;
		public override Grip Grip => Grip.Greatsword;
		protected override int Damage => 108;
		protected override int Speed => 30;
		protected override int Rarity => ItemRarityID.Yellow;
		protected override float SkillCooldown => 12f;
		protected override float BurstCooldown => 18f;
		public override int Combo => 3;
		protected override int ChargedMana => 14;
		protected override float ChargedTime => 1.4f;

		protected override bool SkillReady(Player p, ArmState s) => s.skill <= 0 || s.stance > 0 && s.stacks >= 20;

		protected override void Normal(Player p, ArmState s, Vector2 aim, int step) {
			if (s.stance <= 0) {
				base.Normal(p, s, aim, step);
				return;
			}
			for (int i = -1; i <= 1; i += 2) Bolt(p, p.MountedCenter, aim.RotatedBy(i * 0.35f) * 13f, 0.55f, Attack.Skill, Element, Look.Leaf, Fly.Homing);
			p.velocity = Vector2.Lerp(p.velocity, new Vector2(p.direction * (step % 2 == 0 ? 7f : -7f), -4f), 0.5f);
			s.stacks = Math.Min(20, s.stacks + 3);
			Sound(SoundID.Item5, p.Center);
		}

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			Swing(p, aim, SwingMode.Spin, 1.3f, Attack.Charged, 34);
			Later(p, 20, () => {
				ArmBolt b = Bolt(p, p.MountedCenter + aim * 20f, aim * 15f, 0.9f, Attack.Charged, Element.None, Look.Crescent, Fly.Straight, pierce: -1);
				b.Projectile.scale = 2.4f;
				b.Projectile.timeLeft = 30;
			});
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			if (s.stance > 0) {
				s.stacks = 0;
				bool first = C(p, 2) && s.count[2] == 0;
				s.count[2] = 1;
				s.clock[2] = 900;
				float mult = 5.5f * (first ? 1.8f : 1f);
				bool again = C(p, 6);
				ArmBolt b = Bolt(p, p.MountedCenter + aim * 20f, aim * 20f, 0.5f, Attack.Skill, Element, Look.Spike, Fly.Straight, first ? 8f : 5f, mult, strong: true);
				b.Projectile.scale = 2.2f;
				b.onEnd = at => {
					NPC next = again ? Near(at, 30f).Find(n => n.Distance(at) > 60f) : null;
					if (next != null) Later(p, 10, () => Bolt(p, at, (next.Center - at).SafeNormalize(Vector2.UnitX) * 18f, 0.4f, Attack.Skill, Element, Look.Spike, Fly.Homing, 5f, 3f));
				};
				p.velocity -= aim * 9f;
				Sound(SoundID.Item62, p.Center);
				return;
			}
			s.skill = Cool(p, SkillCooldown);
			s.stance = 600;
			s.stacks = 6;
			s.count[2] = 0;
			Vector2 at = Cursor(p, 24f);
			for (int i = 0; i < 20; i++) Dust.NewDustPerfect(Vector2.Lerp(p.Center, at, i / 20f), DustID.JungleGrass, Vector2.Zero, 0, default, 1.3f).noGravity = true;
			for (int i = 0; i < 14; i++) Later(p, i, () => {
				if (p.Distance(at) > 40f) p.velocity = (at - p.Center).SafeNormalize(Vector2.Zero) * 17f;
				p.fallStart = (int)(p.position.Y / 16f);
			});
			Later(p, 14, () => Blast(p, p.Center, 5f, 1.2f, Attack.Skill, Element, 4f));
			if (C(p, 1)) s.clock[1] = 360;
			Sound(SoundID.Item98, p.Center);
		}

		public override void StanceEnd(Player p, ArmState s) => s.stacks = 0;

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Blast(p, p.Center + aim * 60f, 8f, C(p, 4) ? 4.2f : 2.5f, Attack.Burst, Element, 6f);
			Summon<JungleMask>(p, p.Center, Vector2.Zero, 0f, Attack.Burst);
			if (s.stance > 0) s.stance += 120;
		}

		public override void HoldArm(Player p, ArmState s) {
			if (s.clock[1] > 0) p.moveSpeed += 0.3f;
			if (s.stance <= 0) return;
			p.noFallDmg = true;
			if (s.stance % 30 == 0) s.stacks = Math.Min(20, s.stacks + 1);
			if (s.stacks >= 20 && Main.rand.NextBool(2)) Dust.NewDustPerfect(p.Center + Main.rand.NextVector2CircularEdge(22f, 28f), DustID.GreenFairy, Vector2.Zero, 0, default, 1.2f).noGravity = true;
		}

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			if (C(p, 1) && shot.kind == Attack.Skill) m.CritDamage += 0.6f;
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			if (C(p, 2) && shot.kind == Attack.Skill) Weaken(target, Element, 360);
		}

		public override (int, int) Gauge(Player p, ArmState s) => (s.stacks, s.stance > 0 ? 20 : 0);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BulbPetal>(10).AddIngredient(ItemID.ChlorophyteBar, 12).AddIngredient(ItemID.VineRope, 50).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
