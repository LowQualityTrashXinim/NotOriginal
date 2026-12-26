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
	/// <summary>Lightning rapier with a pistol in the other hand: borrows against its own life, and collects with interest.</summary>
	public class NightwatchRapier : ElementalArm
	{
		public override Element Element => Element.Lightning;
		public override Grip Grip => Grip.Sword;
		protected override int Damage => 138;
		protected override int Speed => 15;
		protected override int Rarity => ItemRarityID.Red;
		protected override float SkillCooldown => 16f;
		protected override float BurstCooldown => 15f;
		protected override int ChargedMana => 10;

		protected override bool SkillReady(Player p, ArmState s) => s.stance > 0 ? s.time <= 0 : s.skill <= 0;

		protected override void Normal(Player p, ArmState s, Vector2 aim, int step) {
			if (s.stance <= 0) {
				base.Normal(p, s, aim, step);
				return;
			}
			Bolt(p, p.MountedCenter + aim * 20f, aim * 24f, 0.95f, Attack.Normal, Element, Look.Icicle, Fly.Straight, pierce: 3);
			E(p).AddBond(0.06f);
			Sound(SoundID.Item41 with { Volume = 0.6f }, p.Center);
		}

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			for (int i = -2; i <= 2; i++) Bolt(p, p.MountedCenter + aim * 20f, aim.RotatedBy(i * 0.14f) * 18f, 0.5f, Attack.Charged, s.stance > 0 ? Element : Element.None, Look.Icicle, Fly.Straight);
			Sound(SoundID.Item36, p.Center);
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			if (s.stance <= 0) {
				s.skill = Cool(p, SkillCooldown);
				s.stance = 480;
				s.clock[6] = 720;
				Sound(SoundID.Item149, p.Center);
				return;
			}
			s.time = 24;
			float bond = E(p).BondShare;
			p.velocity = aim * 17f;
			p.SetImmuneTimeForAllTypes(12);
			Swing(p, aim, SwingMode.Thrust, bond <= 0f ? 1.3f : bond < 1f ? 1.7f : 2.7f, Attack.Normal, 16, bond >= 1f ? 1.6f : 1.25f, Element, true);
			if (bond >= 1f) Blast(p, p.MountedCenter + aim * 50f, 6f, 1f, Attack.Normal, Element, 5f);
			if (bond > 0f) E(p).Heal(p.statLifeMax2 * (bond >= 1f ? 0.6f : 0.08f));
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			E(p).AddBond(1f);
			float more = C(p, 4) ? 1f + Math.Min(1f, 0.5f * E(p).BondShare) : 1f;
			p.SetImmuneTimeForAllTypes(40);
			for (int i = 0; i < 5; i++) Later(p, 6 + i * 7, () => Blast(p, p.MountedCenter + aim * 60f, 7f, more, Attack.Burst, Element, 1f));
			Sound(SoundID.Item122, p.Center);
		}

		public override void HoldArm(Player p, ArmState s) {
			ElementPlayer e = E(p);
			float each = C(p, 2) ? 0.18f : 0.1f;
			if (s.time2 > 0) {
				e.attack[(int)Attack.Normal] += each * s.stacks;
				e.attack[(int)Attack.Burst] += each * s.stacks;
			}
			else s.stacks = 0;
			if (s.clock[6] <= 0 || !C(p, 6)) return;
			p.GetCritChance(DamageClass.Generic) += 10f;
			if (s.stance > 0) p.endurance += 0.25f;
		}

		public override void AnyReaction(Player p, ArmState s, Reaction r, Element with, NPC target) {
			if (r is not (Reaction.Overload or Reaction.Superconduct or Reaction.Electrocharge or Reaction.Quicken or Reaction.Aggravate or Reaction.Hyperbloom)) return;
			s.stacks = Math.Min(3, s.stacks + 1);
			s.time2 = 900;
		}

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			if (S(p).clock[6] > 0 && C(p, 6)) m.CritDamage += 0.5f;
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			ArmState s = S(p);
			if (s.stance <= 0 || !C(p, 1) || s.clock[1] > 0 || shot.kind != Attack.Normal) return;
			s.clock[1] = 72;
			Vector2 at = target.Center;
			for (int i = 0; i < 2; i++) Later(p, 8 + i * 8, () => Blast(p, at, 3f, 0.35f, Attack.Normal, Element, 0f));
		}

		public override (int, int) Gauge(Player p, ArmState s) => ((int)(E(p).BondShare * 100f), 200);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<EldritchSigil>(10).AddIngredient(ItemID.Ectoplasm, 10).AddIngredient<CogAlloy>(8).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
