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
	/// <summary>Grass bow of a forest ranger: every careful shot opens into seeking buds.</summary>
	public class ThicketWarden : ElementalArm
	{
		public override Element Element => Element.Grass;
		public override Grip Grip => Grip.Bow;
		protected override int Damage => 22;
		protected override int Speed => 20;
		protected override int Rarity => ItemRarityID.Orange;
		protected override float SkillCooldown => 12f;
		protected override float BurstCooldown => 12f;
		public override int Combo => 4;
		protected override int ChargedMana => 8;
		protected override float ChargedTime => 2.4f;

		protected override float ChargedPace(Player p, ArmState s) => (s.stacks > 0 ? 1.1f : ChargedTime) * (C(p, 6) ? 0.75f : 1f);

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			if (s.stacks > 0) s.stacks--;
			int buds = C(p, 6) ? 5 : 4;
			ArmBolt b = Bolt(p, p.MountedCenter + aim * 20f, aim * 18f, 1.4f, Attack.Charged, Element, Look.Arrow, Fly.Straight, strong: true);
			if (C(p, 1)) b.Projectile.CritChance += 15;
			b.onEnd = at => {
				for (int i = 0; i < buds; i++) Bolt(p, at, (MathHelper.TwoPi * i / buds).ToRotationVector2() * 7f, i == 4 ? 1f : 0.35f, Attack.Charged, Element, Look.Leaf, Fly.Homing).Projectile.tileCollide = false;
			};
			E(p).Inspire(50f, 4f);
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			Vector2 at = Cursor(p, 35f);
			Summon<MindGrove>(p, at, Vector2.Zero, 0f, Attack.Skill);
			Blast(p, at, MindGrove.Radius, 1.5f, Attack.Skill, Element, 0f);
			s.stacks = 3;
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			for (int i = 0; i < 6; i++) {
				int k = i;
				Later(p, 1 + k * 3, () => Bolt(p, p.MountedCenter, aim.RotatedBy((k - 2.5f) * 0.35f) * 10f, 0.55f, Attack.Burst, Element, Look.Leaf, Fly.Homing, 3f, 0.45f, strong: k % 3 == 0));
			}
			if (C(p, 4)) E(p).Inspire(120f, 8f);
			Sound(SoundID.Item17, p.Center);
		}

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			if (shot.kind is Attack.Charged or Attack.Burst) m.SourceDamage += Math.Min(0.6f, 0.0006f * E(p).mastery);
		}

		public override (int, int) Gauge(Player p, ArmState s) => (s.stacks, 3);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.JungleSpores, 10).AddIngredient(ItemID.Vine, 2).AddIngredient(ItemID.RichMahogany, 30).AddTile(TileID.Anvils).Register();
		}
	}
}
