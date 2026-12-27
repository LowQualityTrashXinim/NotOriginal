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
	/// <summary>Grass greatsword of an architect with taste, debts, and a housemate.</summary>
	public class DraftsmansSquare : ElementalArm
	{
		public override Element Element => Element.Grass;
		public override Grip Grip => Grip.Greatsword;
		public override ArmStyle Style => ArmStyle.Reactor;
		protected override int Speed => 30;
		protected override float SkillCooldown => 13f;
		protected override float BurstCooldown => 17f;
		public override int Combo => 4;
		protected override int ChargedMana => 12;
		protected override float ChargedTime => 1.3f;

		public override int Stars => 4;

		protected override Element Infusion(Player p, ArmState s) => s.stance > 0 ? Element : Element.None;
		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			Blast(p, p.Center, 7f, 1.9f, Attack.Skill, Element, 4f);
			foreach (Projectile o in Main.ActiveProjectiles) {
				if (o.owner != p.whoAmI || o.ModProjectile is not SeedCore seed || o.Distance(p.Center) > 320f) continue;
				Vector2 at = o.Center;
				seed.Take();
				Blast(p, at, 5f, 1.8f, Attack.Skill, Element, 3f);
			}
			Sound(SoundID.Item74, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Blast(p, p.Center, 7f, 2.0f, Attack.Burst, Element, 4f);
			s.stance = 720;
			s.stacks = 0;
			Sound(SoundID.Item29, p.Center);
		}

		public override void HoldArm(Player p, ArmState s) {
			if (s.stance <= 0) return;
			foreach (Reaction r in new[] { Reaction.Bloom, Reaction.Hyperbloom, Reaction.Burgeon }) E(p).reaction[(int)r] += 0.4f;
			E(p).mastery += 20f * s.stacks;
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			ArmState s = S(p);
			if (s.stance <= 0 || shot.kind is not (Attack.Normal or Attack.Charged) || s.time > 0) return;
			s.time = 10;
			s.stacks = Math.Min(5, s.stacks + 1);
		}

		public override void AnyReaction(Player p, ArmState s, Reaction r, Element with, NPC target) {
			if (r != Reaction.Bloom || s.clock[1] > 0) return;
			s.clock[1] = 120;
			E(p).Heal(p.statLifeMax2 * 0.02f);
		}
	}
}
