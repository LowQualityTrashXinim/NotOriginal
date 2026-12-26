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
	/// <summary>Fire spear of a creditor: marks what is owed, collects it in blood, and burns brighter the deeper the debt.</summary>
	public class CrimsonDebt : ElementalArm
	{
		public override Element Element => Element.Fire;
		public override Grip Grip => Grip.Spear;
		protected override int Damage => 340;
		protected override int Speed => 17;
		protected override int Rarity => ItemRarityID.Purple;
		protected override float SkillCooldown => 14f;
		protected override float BurstCooldown => 15f;
		public override int Combo => 6;
		protected override int ChargedMana => 14;

		bool Masked(Player p) => E(p).BondShare >= 0.3f;
		protected override Element Infusion(Player p, ArmState s) => Masked(p) ? Element : Element.None;

		/// <summary>Collects what is owed around you. Returns how many debts there were.</summary>
		int Collect(Player p, ArmState s) {
			int count = 0;
			bool due = false;
			ElementPlayer e = E(p);
			foreach (NPC n in Near(p.Center, 14f)) {
				ArmMarks m = n.GetGlobalNPC<ArmMarks>();
				if (m.debt <= 0) continue;
				count++;
				bool old = m.owed >= 300;
				due |= old;
				m.debt = 0;
				if (e.BondShare < 1.45f) e.AddBond(Math.Min(1.45f - e.BondShare, old ? 0.65f : 0.4f));
				for (int i = 0; i < 12; i++) Dust.NewDustPerfect(Vector2.Lerp(n.Center, p.Center, i / 12f), DustID.CrimsonTorch, Vector2.Zero, 0, default, 1.4f).noGravity = true;
			}
			if (count == 0) return 0;
			if (due && C(p, 2) && s.clock[2] <= 0) {
				s.clock[2] = 600;
				Later(p, 8, () => Blast(p, p.Center, 9f, 4f, Attack.Skill, Element, 6f));
			}
			if (C(p, 4) && s.clock[4] <= 0) {
				s.clock[4] = 600;
				Cut(ref s.burst, 3f);
				Mana(p, 60);
			}
			return count;
		}

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			p.velocity = aim * 15f;
			p.SetImmuneTimeForAllTypes(12);
			Swing(p, aim, SwingMode.Spin, 1f, Attack.Charged, reach: 1.15f);
			Later(p, 8, () => Blast(p, p.Center, 5f, 1f, Attack.Charged, Infusion(p, s), 3f));
			Collect(p, s);
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			int power = Power(p);
			Blast(p, p.Center, 10f, 1.8f, Attack.Skill, Element, 4f);
			foreach (NPC n in Near(p.Center, 10f)) n.GetGlobalNPC<ArmMarks>().Owe(p, 1800, power, Type, C(p, 2));
			s.clock[6] = 1200;
			Sound(SoundID.Item103, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Collect(p, s);
			ElementPlayer e = E(p);
			Blast(p, p.Center, 12f, 5.5f + (C(p, 6) ? 4f * e.BondShare : 0f), Attack.Burst, Element, 7f);
			e.bond = 0;
			e.Heal(p.statLifeMax2 * 0.15f);
			s.skill = 0;
			for (int i = 0; i < 50; i++) Dust.NewDustPerfect(p.Center, DustID.CrimsonTorch, Main.rand.NextVector2CircularEdge(14f, 14f), 0, default, 2f).noGravity = true;
			Sound(SoundID.Item122, p.Center);
		}

		public override void HoldArm(Player p, ArmState s) {
			if (s.clock[6] > 0 && C(p, 6)) p.GetCritChance(DamageClass.Generic) += 10f;
		}

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			ElementPlayer e = E(p);
			if (shot.kind == Attack.Normal && Masked(p)) m.SourceDamage += (C(p, 1) ? 1.25f : 0.83f) * Math.Min(1.45f, e.BondShare);
			if (shot.kind is Attack.Normal or Attack.Burst && C(p, 6) && S(p).clock[6] > 0) m.CritDamage += 0.6f;
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			ArmState s = S(p);
			if (shot.kind != Attack.Normal || !Masked(p) || s.time > 0) return;
			s.time = 4;
			E(p).bond = (int)(E(p).bond * 0.95f);
		}

		public override (int, int) Gauge(Player p, ArmState s) => ((int)(E(p).BondShare * 100f), 145);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Godspark>(8).AddIngredient<OriginFragment>(10).AddIngredient<PenumbralSilk>(10).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
