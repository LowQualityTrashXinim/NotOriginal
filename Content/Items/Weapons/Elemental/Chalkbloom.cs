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
	/// <summary>Stone sword that plants a flower: every hit near it makes the ground bloom.</summary>
	public class Chalkbloom : ElementalArm
	{
		public override Element Element => Element.Stone;
		public override Grip Grip => Grip.Sword;
		protected override int Damage => 47;
		protected override int Speed => 19;
		protected override int Rarity => ItemRarityID.LightPurple;
		protected override float SkillCooldown => 5f;
		protected override float BurstCooldown => 14f;

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			Swing(p, aim, SwingMode.Down, 0.9f, Attack.Charged, 12);
			Later(p, 12, () => { if (p.HeldItem.type == Type) Swing(p, aim, SwingMode.Up, 0.9f, Attack.Charged, 12); });
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			Vector2 at = Cursor(p, 25f);
			Summon<ChalkFlower>(p, at, Vector2.Zero, 0f, Attack.Skill);
			Blast(p, at, 5f, 1.3f, Attack.Skill, Element, 2f);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			s.time = 600;
			float more = 1f + 0.3f * s.count[2];
			s.count[2] = 0;
			for (int i = 1; i <= 3; i++) {
				int k = i;
				Later(p, k * 5, () => Blast(p, p.Center + aim * k * 80f, 5f, 1.2f * more, Attack.Burst, Element, 6f));
			}
			if (Find<ChalkFlower>(p) is not { } flower) return;
			Vector2 mid = flower.Projectile.Center;
			for (int i = 0; i < 7; i++) Later(p, 20 + i * 5, () => {
				var near = Near(mid, ChalkFlower.Radius);
				Vector2 at = near.Count > 0 ? Main.rand.Next(near).Center : mid + Main.rand.NextVector2Circular(150f, 150f);
				Blast(p, at, 3.5f, 0.7f * more, Attack.Burst, Element, 1f);
			});
		}

		public override void HoldArm(Player p, ArmState s) {
			if (s.time > 0) E(p).mastery += 125f;
			if (C(p, 6) && E(p).shield > 0 && Find<ChalkFlower>(p) != null) p.GetDamage(DamageClass.Generic) += 0.17f;
		}

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			if (shot.kind == Attack.Plunge && C(p, 4) && Find<ChalkFlower>(p) != null) m.SourceDamage += 0.6f;
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			ArmState s = S(p);
			if (s.time2 > 0 || Find<ChalkFlower>(p) == null) return;
			s.time2 = 60;
			if (C(p, 1)) Cut(ref s.burst, 0.3f);
			if (!C(p, 2)) return;
			s.count[2] = Math.Min(4, s.count[2] + 1);
			s.clock[2] = 1800;
		}

		public override (int, int) Gauge(Player p, ArmState s) => (s.count[2], C(p, 2) ? 4 : 0);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<ValorShard>(10).AddIngredient(ItemID.CrystalShard, 12).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
