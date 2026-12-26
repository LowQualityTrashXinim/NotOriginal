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
	/// <summary>Fire spear for the edge of life and death: strongest when you are closest to it.</summary>
	public class LastUsher : ElementalArm
	{
		public override Element Element => Element.Fire;
		public override Grip Grip => Grip.Spear;
		protected override int Damage => 265;
		protected override int Speed => 19;
		protected override int Rarity => ItemRarityID.Purple;
		protected override float SkillCooldown => 14f;
		protected override float BurstCooldown => 16f;
		public override int Combo => 6;

		protected override Element Infusion(Player p, ArmState s) => s.stance > 0 ? Element : Element.None;
		static bool Low(Player p) => p.statLife <= p.statLifeMax2 / 2;

		protected override bool FreeCharge(Player p, ArmState s) => s.stance > 0;

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			p.velocity = aim * 13f;
			p.SetImmuneTimeForAllTypes(10);
			Swing(p, aim, SwingMode.Thrust, 1.7f, Attack.Charged, reach: 1.2f, strong: s.stance > 0);
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			s.stance = 540;
			p.statLife = Math.Max(1, p.statLife - (int)(p.statLife * (C(p, 1) ? 0.15f : 0.3f)));
			Blast(p, p.Center, 5f, 0.8f, Attack.Skill, Element, 9f);
			Sound(SoundID.Item103, p.Center);
			for (int i = 0; i < 24; i++) Dust.NewDustPerfect(p.Center, DustID.Torch, Main.rand.NextVector2CircularEdge(6f, 6f), 0, default, 1.8f).noGravity = true;
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			bool low = Low(p);
			int hits = Math.Min(5, Near(p.Center, 10f).Count);
			Blast(p, p.Center, 10f, low ? 4.8f : 3.8f, Attack.Burst, Element, 8f);
			if (C(p, 2)) foreach (NPC n in Near(p.Center, 10f)) n.GetGlobalNPC<ArmMarks>().Plant(p, 480, (int)(Power(p) * 1.6f), Type);
			if (hits > 0) E(p).Heal(p.statLifeMax2 * (low ? 0.09f : 0.06f) * hits);
			Sound(SoundID.Item74, p.Center);
		}

		public override void HoldArm(Player p, ArmState s) {
			if (s.clock[4] > 0) p.GetCritChance(DamageClass.Generic) += 15f;
			if (s.clock[6] > 0) p.GetCritChance(DamageClass.Generic) += 50f;
			if (Low(p)) E(p).element[(int)Element.Fire] += 0.33f;
			if (s.stance > 0 && Main.rand.NextBool(3)) Dust.NewDustPerfect(p.Center + Main.rand.NextVector2Circular(18f, 26f), DustID.Torch, -Vector2.UnitY, 0, default, 1.3f).noGravity = true;
		}

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			if (S(p).stance > 0) m.SourceDamage += Math.Min(0.6f, p.statLifeMax2 / 10 * 0.01f);
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			if (target.life <= 0 && C(p, 4) && target.GetGlobalNPC<ArmMarks>().Blossomed) S(p).clock[4] = 900;
			if (shot.kind == Attack.Charged && S(p).stance > 0) target.GetGlobalNPC<ArmMarks>().Plant(p, 480, C(p, 2) ? (int)(shot.power * 1.6f) : shot.power, Type);
		}

		public override bool LastChance(Player p, ArmState s) {
			if (!C(p, 6) || !Common.Utilities.Kit.LastStand(p, 0.25f, 120f)) return false;
			s.clock[6] = 600;
			return true;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<OriginFragment>(12).AddIngredient(ItemID.Ectoplasm, 15).AddIngredient(ItemID.Torch, 99).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
