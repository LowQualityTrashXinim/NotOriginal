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
	/// <summary>Grass sword of a scholar: mirrors of light repeat every argument.</summary>
	public class MirroredSyllogism : ElementalArm
	{
		public override Element Element => Element.Grass;
		public override Grip Grip => Grip.Sword;
		protected override int Damage => 75;
		protected override int Speed => 17;
		protected override int Rarity => ItemRarityID.Yellow;
		protected override float SkillCooldown => 14f;
		protected override float BurstCooldown => 14f;

		// s.stacks: mirrors; s.stance: until the next one fades.
		protected override Element Infusion(Player p, ArmState s) => s.stacks > 0 ? Element : Element.None;

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			Swing(p, aim, SwingMode.Down, 1f, Attack.Charged, 12);
			Later(p, 12, () => { if (p.HeldItem.type == Type) Swing(p, aim, SwingMode.Up, 1f, Attack.Charged, 12); });
		}

		void Mirror(Player p, ArmState s, int n) {
			for (int i = 0; i < n; i++) {
				if (C(p, 2)) E(p).Inspire(50f * (s.count[2] = Math.Min(4, s.count[2] + 1)), 8f);
				s.clock[2] = 480;
				if (s.stacks >= 3) {
					if (C(p, 6)) s.clock[6] = 360;
					continue;
				}
				s.stacks++;
			}
			s.stance = 240;
			if (Find<MirrorRing>(p) == null) Summon<MirrorRing>(p, p.Center, Vector2.Zero, 0f, Attack.Skill);
		}

		public override void StanceEnd(Player p, ArmState s) {
			if (--s.stacks > 0) s.stance = 240;
			else s.stacks = 0;
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			p.velocity = aim * 17f;
			p.SetImmuneTimeForAllTypes(14);
			Later(p, 10, () => Blast(p, p.Center, 5f, 2.2f, Attack.Skill, Element, 4f));
			Mirror(p, s, s.stacks == 0 ? 2 : 1);
			Sound(SoundID.Item29, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			int used = s.stacks;
			s.stacks = s.stance = 0;
			for (int i = 0; i < 4 + 2 * used; i++) Later(p, 4 + i * 6, () => Blast(p, p.Center + Main.rand.NextVector2Circular(80f, 50f), 8f, 0.9f, Attack.Burst, Element, 1f));
			Later(p, 120, () => {
				int back = C(p, 6) ? 3 : 3 - used;
				if (back > 0) Mirror(p, s, back);
			});
			if (!C(p, 4)) return;
			E(p).Inspire(60f * Math.Max(1, used), 15f);
			s.clock[4] = 900;
		}

		public override void HoldArm(Player p, ArmState s) {
			if (s.clock[4] > 0) E(p).element[(int)Element] += 0.2f;
			if (s.clock[6] > 0) p.GetCritChance(DamageClass.Generic) += 10f;
		}

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			if (shot.kind is Attack.Skill or Attack.Burst) m.SourceDamage += Math.Min(1f, 0.001f * E(p).mastery);
			if (S(p).clock[6] > 0) m.CritDamage += 0.5f;
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			ArmState s = S(p);
			if (shot.kind is Attack.Charged or Attack.Plunge && s.time2 <= 0) {
				s.time2 = 720;
				Mirror(p, s, 1);
			}
			if (s.stacks <= 0 || s.time > 0 || shot.kind is not (Attack.Normal or Attack.Charged or Attack.Plunge)) return;
			s.time = 96;
			Arms.Blast(p, target.Center, 5f, shot, 0.5f * s.stacks, Element, Attack.Skill, 1f);
			if (C(p, 1)) Cut(ref s.skill, 1.2f);
		}

		public override (int, int) Gauge(Player p, ArmState s) => (s.stacks, 3);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.ChlorophyteBar, 12).AddIngredient(ItemID.CrystalShard, 15).AddIngredient<ArchiveFragment>(6).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
