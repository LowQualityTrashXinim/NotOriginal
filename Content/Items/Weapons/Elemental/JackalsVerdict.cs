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
	/// <summary>Lightning spear of a judge: takes on the jackal, and passes sentence when the eye opens.</summary>
	public class JackalsVerdict : ElementalArm
	{
		public override Element Element => Element.Lightning;
		public override Grip Grip => Grip.Spear;
		protected override int Damage => 57;
		protected override int Speed => 18;
		protected override int Rarity => ItemRarityID.Pink;
		protected override float SkillCooldown => 7f;
		protected override float BurstCooldown => 20f;
		public override int Combo => 4;
		protected override int ChargedMana => 10;

		protected override Element Infusion(Player p, ArmState s) => s.stance > 0 ? Element : Element.None;

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			p.velocity = aim * 11f;
			Swing(p, aim, SwingMode.Thrust, 1.5f, Attack.Charged, reach: 1.1f);
		}

		protected override float Pace(Player p, ArmState s) => s.clock[1] > 0 ? 1.2f : 1f;

		/// <summary>The eye: open for the last 1.5 of every 4 seconds of the stance.</summary>
		static bool Eye(ArmState s) => s.stance > 0 && s.stance % 240 < 90;

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			Sound(SoundID.Item94, p.Center);
			if (s.stance <= 0) {
				s.skill = Cool(p, SkillCooldown);
				p.velocity = aim * 15f;
				p.SetImmuneTimeForAllTypes(12);
				Swing(p, aim, SwingMode.Thrust, 1.7f, Attack.Skill, 18, 1.2f, Element, true);
				return;
			}
			bool eye = Eye(s);
			s.skill = Cool(p, 3f);
			if (s.stacks < 4) {
				s.stacks++;
				s.stance += 90;
			}
			Blast(p, p.MountedCenter + aim * 50f, 6f, eye ? 2.7f : 2f, Attack.Skill, Element, 4f);
			if (!eye) return;
			for (int i = -1; i <= 1; i++) Dart(p, aim.RotatedBy(i * 0.4f));
			if (C(p, 1)) s.clock[1] = 600;
			if (C(p, 6)) s.count[6] = Math.Min(8, s.count[6] + 4);
			s.clock[6] = 480;
		}

		void Dart(Player p, Vector2 dir) => Bolt(p, p.MountedCenter, dir * 13f, 0.6f, Attack.Skill, Element, Look.Spike, Fly.Homing).Projectile.tileCollide = false;

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			s.stance = 720;
			s.stacks = 0;
			s.skill = 0;
			Blast(p, p.Center, 6f, 1f, Attack.Burst, Element, 5f);
			if (C(p, 1)) s.clock[1] = 600;
			if (C(p, 6)) {
				s.count[6] = 4;
				s.clock[6] = 480;
			}
			Sound(SoundID.NPCDeath10, p.Center);
		}

		public override void HoldArm(Player p, ArmState s) {
			if (s.stance <= 0) return;
			E(p).mastery += 100f;
			E(p).element[(int)Element] += 0.08f * s.count[2];
			if (!Eye(s)) return;
			for (int i = 0; i < 2; i++) Dust.NewDustPerfect(p.Top - new Vector2(Main.rand.NextFloat(-12f, 12f), 16f), DustID.WitherLightning, Vector2.Zero, 0, default, 1.2f).noGravity = true;
		}

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			if (S(p).stance > 0) m.SourceDamage += 0.002f * E(p).mastery;
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			ArmState s = S(p);
			if (s.stance <= 0 || shot.kind != Attack.Normal) return;
			if (C(p, 2)) {
				s.count[2] = Math.Min(5, s.count[2] + 1);
				s.clock[2] = 240;
			}
			if (s.count[6] <= 0 || s.time > 0) return;
			s.time = 24;
			s.count[6]--;
			Dart(p, Main.rand.NextVector2Unit());
		}

		public override void AnyReaction(Player p, ArmState s, Reaction r, Element with, NPC target) {
			if (s.stance > 0 && C(p, 4) && r is Reaction.Overload or Reaction.Superconduct or Reaction.Electrocharge or Reaction.Quicken or Reaction.Aggravate or Reaction.Hyperbloom && s.stance > 0) Mana(p, 8);
		}

		public override (int, int) Gauge(Player p, ArmState s) => (s.count[6], C(p, 6) ? 8 : 0);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.AncientBattleArmorMaterial, 2).AddIngredient(ItemID.SoulofMight, 10).AddIngredient<MirageSilk>(8).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
