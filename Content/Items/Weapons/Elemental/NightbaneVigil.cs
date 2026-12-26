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
	/// <summary>Wind spear for one who fights alone: puts on a mask, pays in blood, and falls again and again.</summary>
	public class NightbaneVigil : ElementalArm
	{
		public override Element Element => Element.Wind;
		public override Grip Grip => Grip.Spear;
		protected override int Damage => 122;
		protected override int Speed => 18;
		protected override int Rarity => ItemRarityID.Red;
		protected override float SkillCooldown => 8f;
		protected override float BurstCooldown => 18f;
		public override int Combo => 6;

		protected override Element Infusion(Player p, ArmState s) => s.stance > 0 ? Element : Element.None;

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			Swing(p, new Vector2(p.direction * 0.4f, -1f).SafeNormalize(-Vector2.UnitY), SwingMode.Thrust, 1.5f, Attack.Charged);
			p.velocity.Y = Math.Min(p.velocity.Y, -9f);
			Launch(p.Center, 5f, 9f);
		}

		public override void Land(Player p) {
			ArmState s = S(p);
			bool mask = s.stance > 0;
			Slam(p, mask ? 10f : 6f, 2.2f);
			if (mask && C(p, 6) && s.charges > 0 && Near(p.Bottom, 10f).Count >= 2) s.charges--;
		}

		public override int Charges => C(Main.LocalPlayer, 1) ? 4 : 3;
		protected override bool SkillReady(Player p, ArmState s) => s.charges < Charges && s.time <= 0;

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			Spend(p, s);
			if (s.time2 <= 0) s.stacks = 0;
			s.time = 12;
			Swing(p, aim, SwingMode.Thrust, 2.3f * (1f + 0.1f * s.stacks), Attack.Skill, 16, 1.15f, Element, true);
			s.stacks = Math.Min(3, s.stacks + 1);
			s.time2 = 420;
			p.SetImmuneTimeForAllTypes(14);
			for (int i = 0; i < 12; i++) Later(p, i, () => {
				p.velocity = aim * 20f;
				p.fallStart = (int)(p.position.Y / 16f);
			});
			Later(p, 12, () => p.velocity *= 0.35f);
			Sound(SoundID.Item66, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			s.stance = 900;
			Blast(p, p.Center, 6f, 1f, Attack.Burst, Element, 6f);
			Sound(SoundID.NPCDeath52, p.Center);
		}

		public override void HoldArm(Player p, ArmState s) {
			if (C(p, 4) && p.statLife < p.statLifeMax2 / 2) p.statDefense += p.statDefense / 2;
			if (s.stance <= 0) return;
			p.jumpSpeedBoost += 5f;
			p.noFallDmg = true;
			if (s.stance % 40 == 0 && p.statLife > p.statLifeMax2 / 10) p.statLife = Math.Max(p.statLifeMax2 / 10, p.statLife - Math.Max(1, p.statLifeMax2 / 100));
			if (Main.rand.NextBool(3)) Dust.NewDustPerfect(p.Center + Main.rand.NextVector2Circular(16f, 24f), DustID.Shadowflame, -Vector2.UnitY).noGravity = true;
		}

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			ArmState s = S(p);
			if (s.stance > 0) m.SourceDamage += 0.4f + 0.05f * ((900 - s.stance) / 180);
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			ArmState s = S(p);
			if (!C(p, 2) || shot.kind != Attack.Skill || s.stance > 0 || s.clock[2] > 0) return;
			s.clock[2] = 30;
			Cut(ref s.burst, 1f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<EldritchSigil>(12).AddIngredient<PenumbralSilk>(8).AddIngredient(ItemID.Ectoplasm, 10).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
