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
	/// <summary>Lightning spear of eternity: gathers everyone's resolve, and lets it go in one cut.</summary>
	public class ThundersRepose : ElementalArm
	{
		public override Element Element => Element.Lightning;
		public override Grip Grip => Grip.Spear;
		protected override int Damage => 228;
		protected override int Speed => 19;
		protected override int Rarity => ItemRarityID.Red;
		protected override float SkillCooldown => 10f;
		protected override float BurstCooldown => 18f;
		protected override int ChargedMana => 12;

		protected override Element Infusion(Player p, ArmState s) => s.stance > 0 ? Element : Element.None;

		protected override void Normal(Player p, ArmState s, Vector2 aim, int step) {
			if (s.stance <= 0) {
				base.Normal(p, s, aim, step);
				return;
			}
			bool last = step == Combo - 1;
			Swing(p, aim, last ? SwingMode.Spin : step % 2 == 0 ? SwingMode.Down : SwingMode.Up, last ? 1.5f : 1.1f, Attack.Burst, reach: 1.2f);
		}

		protected override void Charged(Player p, ArmState s, Vector2 aim) => Swing(p, aim, SwingMode.Up, s.stance > 0 ? 2f : 1.5f, s.stance > 0 ? Attack.Burst : Attack.Charged, reach: 1.15f);

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			Blast(p, p.Center + aim * 30f, 7f, 1.6f, Attack.Skill, Element, 4f);
			Summon<StormEye>(p, p.Center, Vector2.Zero, 0f, Attack.Skill);
		}

		// s.stacks: Resolve gathered; s.charges: Resolve the current stillness was opened with.
		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			s.charges = s.stacks;
			s.stacks = 0;
			s.stance = 420;
			s.count[6] = 0;
			float mult = 4f + 0.05f * s.charges;
			p.SetImmuneTimeForAllTypes(30);
			Later(p, 10, () => {
				Blast(p, p.MountedCenter + aim * 110f, 11f, mult, Attack.Burst, Element, 6f);
				for (int i = -20; i <= 20; i++) Dust.NewDustPerfect(p.MountedCenter + aim * 110f + aim.RotatedBy(1.2f) * i * 9f, DustID.WitherLightning, Vector2.Zero, 0, default, 1.8f).noGravity = true;
				Sound(SoundID.Item122, p.Center);
			});
		}

		public override void StanceEnd(Player p, ArmState s) {
			if (C(p, 4)) E(p).Rally(0.25f, 10f);
		}

		public override void HoldArm(Player p, ArmState s) => E(p).element[(int)Element] += p.statManaMax2 / 15 * 0.01f;

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			if (shot.kind != Attack.Burst) return;
			if (S(p).stance > 0) m.SourceDamage += 0.012f * S(p).charges;
			if (C(p, 2)) m.ArmorPenetration += target.defense * 0.6f;
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			ArmState s = S(p);
			if (s.stance <= 0 || shot.kind != Attack.Burst || s.time > 0) return;
			s.time = 30;
			Mana(p, 4);
			if (!C(p, 6) || s.count[6] >= 10) return;
			s.count[6]++;
			E(p).CutBursts(Type, 0.5f);
		}

		public override (int, int) Gauge(Player p, ArmState s) => (s.stacks, 60);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.LunarBar, 12).AddIngredient(ItemID.FragmentVortex, 12).AddIngredient<EldritchSigil>(8).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
