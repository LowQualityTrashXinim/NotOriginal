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
	/// <summary>Water tome that heals: a moon jelly keeps watch, and a gown of tides turns attacks into care.</summary>
	public class MoonjellyGrimoire : ElementalArm
	{
		public override Element Element => Element.Water;
		public override Grip Grip => Grip.Tome;
		protected override int Damage => 21;
		protected override int Speed => 26;
		protected override int Rarity => ItemRarityID.Orange;
		protected override float SkillCooldown => 14f;
		protected override float BurstCooldown => 20f;
		public override int Combo => 3;
		protected override int ChargedMana => 12;
		protected override float ChargedTime => 1.4f;

		protected override void Normal(Player p, ArmState s, Vector2 aim, int step) {
			Bolt(p, p.MountedCenter + aim * 16f, aim * 11f, step == 2 ? 1.3f : 1f, Attack.Normal, Element, Look.Splash, Fly.Homing);
			if (s.stance > 0 && step == 2 && C(p, 1)) for (int i = -1; i <= 1; i += 2) Bolt(p, p.MountedCenter, aim.RotatedBy(i * 0.7f) * 9f, 0.6f, Attack.Normal, Element, Look.Splash, Fly.Homing);
		}

		protected override float Pace(Player p, ArmState s) => s.stance > 0 && C(p, 4) ? 1.15f : 1f;

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			Vector2 at = Cursor(p, 40f);
			Later(p, 10, () => Blast(p, at, 5f, 1.7f, Attack.Charged, Element, 5f));
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			Summon<MoonJelly>(p, Cursor(p, 25f), Vector2.Zero, 0f, Attack.Skill);
			Sound(SoundID.Item86, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Blast(p, p.Center, 9f, 1.8f, Attack.Burst, Element, 4f);
			s.stance = 600;
			Find<MoonJelly>(p)?.Renew();
		}

		public override void HoldArm(Player p, ArmState s) {
			p.waterWalk = true;
			if (s.stance > 0 && C(p, 6) && p.statLife > p.statLifeMax2 * 0.8f) E(p).element[(int)Element.Water] += 0.3f;
		}

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			if (S(p).stance > 0) m.SourceDamage += p.statLifeMax2 / 15 * 0.01f;
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			ArmState s = S(p);
			if (s.stance <= 0 || s.time > 0 || shot.kind is not (Attack.Normal or Attack.Charged)) return;
			s.time = 30;
			E(p).Heal((1f + p.statLifeMax2 * 0.006f) * (C(p, 2) && p.statLife < p.statLifeMax2 / 2 ? 2f : 1f));
			if (C(p, 4)) Mana(p, 6);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Coral, 12).AddIngredient(ItemID.SharkFin, 3).AddIngredient(ItemID.GlowingMushroom, 25).AddIngredient(ItemID.Book).AddTile(TileID.Bookcases).Register();
		}
	}
}
