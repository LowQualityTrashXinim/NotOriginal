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
	/// <summary>Fire greatsword: three burning slashes, and a firebird for a finish.</summary>
	public class Dawnwing : ElementalArm
	{
		public override Element Element => Element.Fire;
		public override Grip Grip => Grip.Greatsword;
		protected override int Damage => 44;
		protected override int Speed => 32;
		protected override int Rarity => ItemRarityID.LightRed;
		protected override float SkillCooldown => 10f;
		protected override float BurstCooldown => 14f;
		public override int Combo => 4;
		protected override int ChargedMana => 12;
		protected override float ChargedTime => 1.4f;

		protected override Element Infusion(Player p, ArmState s) => s.stance > 0 ? Element : Element.None;

		protected override void Normal(Player p, ArmState s, Vector2 aim, int step) {
			float strong = s.charges > 0 ? C(p, 6) ? 1.7f : 1.3f : 1f;
			if (s.charges > 0) s.charges--;
			Swing(p, aim, step % 2 == 0 ? SwingMode.Down : SwingMode.Up, (step == Combo - 1 ? 1.4f : 1f) * strong, Attack.Normal);
		}

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			Swing(p, aim, SwingMode.Spin, 0.8f, Attack.Charged, 40);
			for (int i = 1; i <= 2; i++) Later(p, i * 14, () => Blast(p, p.Center, 5f, 0.8f, Attack.Charged, Infusion(p, s), 2f));
		}

		// s.stacks: slashes used; s.time: the window for the next one.
		protected override bool SkillReady(Player p, ArmState s) => s.skill <= 0;

		public override void HoldArm(Player p, ArmState s) {
			if (s.stacks > 0 && s.time == 0) End(p, s);
			if (s.count[2] > 0) p.GetDamage(DamageClass.Generic) += 0.1f * s.count[2];
			if (s.stance > 0) E(p).element[(int)Element.Fire] += 0.2f;
		}

		void End(Player p, ArmState s) {
			s.stacks = 0;
			s.skill = Cool(p, SkillCooldown);
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			float mult = s.stacks switch { 0 => 1.3f, 1 => 1.4f, _ => 1.9f };
			if (C(p, 4) && s.stacks > 0 && s.time > 120) mult *= 1.4f;
			p.velocity = aim * 9f;
			Swing(p, aim, s.stacks % 2 == 0 ? SwingMode.Up : SwingMode.Down, mult, Attack.Skill, 22, 1.15f, Element, true);
			Sound(SoundID.Item74, p.Center);
			s.time = 240;
			s.charges = 2;
			if (++s.stacks >= 3) End(p, s);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Blast(p, p.Center, 5f, 1.2f, Attack.Burst, Element, 10f);
			Summon<EmberBird>(p, p.Center + aim * 40f, aim * 11f, 2f, Attack.Burst);
			Sound(SoundID.Item73, p.Center);
			s.stance = 600;
		}

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			if (target.life > target.lifeMax / 2) m.SourceDamage += C(p, 1) ? 0.3f : 0.15f;
		}

		protected override float Pace(Player p, ArmState s) => 1f + 0.05f * s.count[2] + (s.charges > 0 && C(p, 6) ? 0.3f : 0f);

		public override void OnHurt(Player p, ArmState s, Player.HurtInfo info) {
			if (!C(p, 2)) return;
			s.count[2] = Math.Min(3, s.count[2] + 1);
			s.clock[2] = 600;
		}

		public override (int, int) Gauge(Player p, ArmState s) => (s.charges, 2);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.HellstoneBar, 15).AddIngredient<EmberBronze>(8).AddIngredient(ItemID.Fireblossom, 4).AddTile(TileID.Anvils).Register();
		}
	}
}
