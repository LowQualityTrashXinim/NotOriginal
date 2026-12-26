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
	/// <summary>Fire bow of a stage magician: pays with life, and pulls the finale out of a hat.</summary>
	public class SleightOfFlame : ElementalArm
	{
		public override Element Element => Element.Fire;
		public override Grip Grip => Grip.Bow;
		protected override int Damage => 54;
		protected override int Speed => 20;
		protected override int Rarity => ItemRarityID.Pink;
		protected override float SkillCooldown => 14f;
		protected override float BurstCooldown => 15f;
		public override int Combo => 4;
		protected override float ChargedTime => 2.2f;

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			bool paid = p.statLife > p.statLifeMax2 * 0.6f;
			bool two = C(p, 1) && s.clock[1] <= 0;
			if (two) s.clock[1] = 900;
			if (paid) {
				p.statLife -= p.statLifeMax2 * 12 / 100;
				s.stacks = Math.Min(5, s.stacks + (two ? 2 : 1));
			}
			Bolt(p, p.MountedCenter + aim * 20f, aim * 18f, 1.9f, Attack.Charged, Element, Look.Arrow, Fly.Straight, strong: true).onEnd = at => {
				for (int i = 0; i < (two ? 2 : 1); i++) Summon<TopHat>(p, at + new Vector2(i * 40f, 0f), Vector2.Zero, 0f, Attack.Charged, one: !C(p, 1)).extra = paid ? 0.6f : 0f;
			};
			if (C(p, 6)) Later(p, 12, () => Bolt(p, p.MountedCenter + aim * 20f, aim * 14f, 0.9f, Attack.Charged, Element, Look.Cracker, Fly.Homing, 3f, 0.6f));
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			Blast(p, p.MountedCenter + aim * 80f, 7f, 1.6f + 0.5f * s.stacks, Attack.Skill, Element, 6f);
			if (s.stacks > 0) E(p).Heal(p.statLifeMax2 * 0.03f * s.stacks);
			s.stacks = 0;
			foreach (Projectile o in Main.ActiveProjectiles) if (o.owner == p.whoAmI && o.ModProjectile is TopHat) o.Kill();
			for (int i = 0; i < 30; i++) Dust.NewDustPerfect(p.MountedCenter, Main.rand.NextBool() ? DustID.Torch : DustID.Confetti, aim.RotatedByRandom(0.6f) * Main.rand.NextFloat(4f, 12f), 0, default, 1.4f);
			Sound(SoundID.Item45, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) => Summon<SparkParade>(p, p.Center, Vector2.Zero, 0f, Attack.Burst);

		public override void HoldArm(Player p, ArmState s) {
			// Focus builds while the bow is out: 1 every 2 seconds, up to 3.
			s.time = C(p, 2) ? Math.Min(361, s.time + 2) : 0;
		}

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			if (ElementNPC.Of(target).Has(Element.Fire)) m.SourceDamage += 0.25f;
			m.CritDamage += 0.15f * (S(p).time / 120);
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			if (C(p, 4) && shot.kind == Attack.Charged) Weaken(target, Element, 360);
		}

		public override (int, int) Gauge(Player p, ArmState s) => (s.stacks, 5);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<EmberBronze>(10).AddIngredient(ItemID.SoulofFright, 8).AddIngredient(ItemID.Silk, 10).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
