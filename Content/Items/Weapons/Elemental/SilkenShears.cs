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
	/// <summary>Stone sword of a tailor: folded dolls cut to measure, and defense is part of the pattern.</summary>
	public class SilkenShears : ElementalArm
	{
		public override Element Element => Element.Stone;
		public override Grip Grip => Grip.Sword;
		protected override int Damage => 133;
		protected override int Speed => 16;
		protected override int Rarity => ItemRarityID.Red;
		protected override float SkillCooldown => 13f;
		protected override float BurstCooldown => 14f;
		public override int Combo => 4;

		protected override Element Infusion(Player p, ArmState s) => s.stance > 0 ? Element : Element.None;
		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			Swing(p, aim, SwingMode.Down, 1f, Attack.Charged, 12);
			Later(p, 12, () => { if (p.HeldItem.type == Type) Swing(p, aim, SwingMode.Up, 1f, Attack.Charged, 12); });
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, C(p, 6) ? SkillCooldown - 5f : SkillCooldown);
			s.stance = 300;
			p.velocity = aim * 16f;
			p.SetImmuneTimeForAllTypes(12);
			Swing(p, aim, SwingMode.Up, 2f, Attack.Skill, 20, 1.3f, Element, true);
			foreach (Projectile o in Main.ActiveProjectiles) if (o.owner == p.whoAmI && o.ModProjectile is PaperDoll) o.Kill();
			Summon<PaperDoll>(p, p.Center, Vector2.Zero, 0f, Attack.Skill, one: false);
			if (C(p, 1) || Find<StonePillar>(p) != null || Find<ChalkFlower>(p) != null || Find<StrawBull>(p) != null) Summon<PaperDoll>(p, p.Center, Vector2.Zero, 0f, Attack.Skill, one: false).side = -1;
			if (C(p, 4)) {
				s.count[4] = 3;
				s.clock[4] = 480;
			}
			Sound(SoundID.Item71, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			for (int i = 0; i < 2; i++) Later(p, 4 + i * 14, () => {
				Blast(p, p.Center, 10f, 2f, Attack.Burst, Element, 5f);
				Sound(SoundID.Item71, p.Center);
			});
			if (C(p, 2)) for (int i = 1; i <= 3; i++) Later(p, i * 180, () => Extra(p, 1.7f));
		}

		void Extra(Player p, float mult) {
			if (Near(p.Center, 26f) is { Count: > 0 } near) Blast(p, near[0].Center, 5f, 1.1f * mult, Attack.Skill, Element, 2f);
		}

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			// The dolls add defense themselves; these are the sword's own hits.
			if (shot.kind == Attack.Burst || shot.kind == Attack.Skill && S(p).stance > 275) m.SourceDamage.Flat += p.statDefense;
			if (shot.kind == Attack.Normal && C(p, 6)) m.SourceDamage.Flat += p.statDefense * 1.5f;
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			ArmState s = S(p);
			if (s.count[4] <= 0 || s.time > 0 || shot.kind is not (Attack.Normal or Attack.Charged)) return;
			s.time = 40;
			s.count[4]--;
			Extra(p, 1.7f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PharaohsGilt>(10).AddIngredient<PenumbralSilk>(10).AddIngredient(ItemID.Silk, 20).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
