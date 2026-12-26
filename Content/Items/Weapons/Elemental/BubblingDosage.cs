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
	/// <summary>Water bow of a head nurse: bubbles that bounce, burst and cure.</summary>
	public class BubblingDosage : ElementalArm
	{
		public override Element Element => Element.Water;
		public override Grip Grip => Grip.Bow;
		protected override int Damage => 27;
		protected override int Speed => 19;
		protected override int Rarity => ItemRarityID.Orange;
		protected override float SkillCooldown => 14f;
		protected override float BurstCooldown => 16f;
		public override int Combo => 3;
		protected override float ChargedTime => 1.9f;

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			Bolt(p, p.MountedCenter + aim * 20f, aim * 17f, 1.5f, Attack.Charged, Element, Look.Arrow, Fly.Straight, strong: true);
			for (int i = -1; i <= 1; i++) Bolt(p, p.MountedCenter, aim.RotatedBy(i * 0.5f) * 5f, 0.35f, Attack.Charged, Element, Look.Splash, Fly.Homing);
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, down ? SkillCooldown + 4f : SkillCooldown);
			s.time2 = 1080;
			Summon<CureBubble>(p, p.MountedCenter + aim * 20f, aim * 10f, 0f, Attack.Skill).big = down;
			if (C(p, 2)) E(p).Shield(p.statLifeMax2 * 15 / 100, 900);
			Sound(SoundID.Item85, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			TideStream t = Summon<TideStream>(p, p.Center, Vector2.Zero, 0f, Attack.Burst);
			t.mult = 0.45f;
			if (C(p, 4)) t.Projectile.timeLeft = 240;
		}

		public override void HoldArm(Player p, ArmState s) {
			if (s.time2 > 0) E(p).element[(int)Element.Water] += 0.08f;
		}

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			if (shot.kind != Attack.Burst || !C(p, 6) || S(p).clock[6] <= 0) return;
			if (Main.rand.NextBool(5)) m.SetCrit();
			m.CritDamage += 0.5f;
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			if (C(p, 2) && shot.kind is Attack.Skill or Attack.Burst) Weaken(target, Element.Water, 480);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Bone, 40).AddIngredient(ItemID.Sapphire, 8).AddIngredient(ItemID.Gel, 30).AddTile(TileID.Anvils).Register();
		}
	}
}
