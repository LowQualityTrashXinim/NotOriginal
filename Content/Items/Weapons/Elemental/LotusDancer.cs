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
	/// <summary>Water sword for a dance: three steps, and the water around you starts to bloom.</summary>
	public class LotusDancer : ElementalArm
	{
		public override Element Element => Element.Water;
		public override Grip Grip => Grip.Sword;
		protected override int Damage => 47;
		protected override int Speed => 18;
		protected override int Rarity => ItemRarityID.LightPurple;
		protected override float SkillCooldown => 14f;
		protected override float BurstCooldown => 18f;
		public override int Combo => 3;

		protected override Element Infusion(Player p, ArmState s) => s.stance > 0 ? Element : Element.None;

		protected override void Charged(Player p, ArmState s, Vector2 aim) => Swing(p, aim, SwingMode.Spin, 1.3f, Attack.Charged);

		protected override bool SkillReady(Player p, ArmState s) => s.skill <= 0 || s.stance > 0;

		protected override void Normal(Player p, ArmState s, Vector2 aim, int step) {
			if (s.stance <= 0) {
				base.Normal(p, s, aim, step);
				return;
			}
			bool moon = ++s.stacks >= 3;
			Swing(p, aim, s.stacks % 2 == 0 ? SwingMode.Up : SwingMode.Down, 0.6f, Attack.Skill, element: Element);
			ArmBolt wave = Bolt(p, p.MountedCenter + aim * 20f, aim * (moon ? 12f : 15f), moon ? 2.6f * (C(p, 1) ? 1.65f : 1f) : 1.2f, Attack.Skill, Element, Look.Crescent, Fly.Straight, pierce: -1, strong: true);
			wave.Projectile.scale = moon ? 3f : 2f;
			wave.Projectile.Resize(moon ? 64 : 44, moon ? 64 : 44);
			wave.Projectile.timeLeft = moon ? 45 : 26;
			wave.Projectile.tileCollide = false;
			if (moon) End(p, s);
		}

		void End(Player p, ArmState s) {
			s.stance = 0;
			s.stacks = 0;
			E(p).bounty = 900;
			if (C(p, 4)) s.clock[4] = 480;
		}

		public override void StanceEnd(Player p, ArmState s) => s.stacks = 0;

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			if (s.stance > 0) {
				Summon<LotusWheel>(p, p.Center, Vector2.Zero, 0f, Attack.Skill);
				Sound(SoundID.Item86, p.Center);
				End(p, s);
				return;
			}
			s.skill = Cool(p, SkillCooldown);
			s.stance = 480;
			s.stacks = 0;
			Blast(p, p.Center, 5f, 1.2f, Attack.Skill, Element, 3f);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Vector2 at = p.Center;
			Blast(p, at, 10f, 2f, Attack.Burst, Element, 3f);
			Later(p, 90, () => Blast(p, at, 10f, 2.6f, Attack.Burst, Element, 3f));
		}

		public override void HoldArm(Player p, ArmState s) {
			ElementPlayer e = E(p);
			e.reaction[(int)Reaction.Bloom] += e.bounty > 0 ? 0.5f + p.statLifeMax2 / 10 * 0.01f : 0f;
			if (C(p, 6)) p.GetCritChance(DamageClass.Generic) += Math.Min(25, p.statLifeMax2 / 25);
		}

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			if (shot.kind == Attack.Burst && S(p).clock[4] > 0) m.SourceDamage += 0.5f;
			if (C(p, 6)) m.CritDamage += Math.Min(0.5f, p.statLifeMax2 / 25 * 0.02f);
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			if (C(p, 2) && shot.element == Element) Weaken(target, Element, 600);
		}

		public override (int, int) Gauge(Player p, ArmState s) => (s.stacks, s.stance > 0 ? 3 : 0);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<SirenScale>(10).AddIngredient(ItemID.SoulofLight, 8).AddIngredient(ItemID.Waterleaf, 6).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
