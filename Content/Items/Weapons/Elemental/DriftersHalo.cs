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
	/// <summary>Wind tome for someone who would rather not touch the ground.</summary>
	public class DriftersHalo : ElementalArm
	{
		public override Element Element => Element.Wind;
		public override Grip Grip => Grip.Tome;
		protected override int Damage => 60;
		protected override int Speed => 16;
		protected override int Rarity => ItemRarityID.Yellow;
		protected override float SkillCooldown => 6f;
		protected override float BurstCooldown => 14f;
		public override int Combo => 3;
		protected override int ChargedMana => 12;
		protected override float ChargedTime => 1.4f;

		protected override bool SkillReady(Player p, ArmState s) => s.skill <= 0 || s.stance > 0;
		protected override float Pace(Player p, ArmState s) => s.stance > 0 && C(p, 1) ? 1.15f : 1f;

		protected override void Normal(Player p, ArmState s, Vector2 aim, int step) {
			bool up = s.stance > 0;
			ArmBolt b = Bolt(p, p.MountedCenter + aim * 20f, aim * 15f, (step == 2 ? 1.3f : 1f) * (up ? 1.2f : 1f), Attack.Normal, Element, Look.Crescent, Fly.Straight, up ? 2.5f : 0f, 0.35f);
			b.Projectile.scale = up ? 1.7f : 1.3f;
			b.Projectile.timeLeft = 50;
			if (up && C(p, 6)) Later(p, 5, () => Bolt(p, p.MountedCenter + aim * 20f, aim * 15f, 0.5f, Attack.Normal, Element, Look.Crescent, Fly.Straight));
		}

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			Vector2 at = Cursor(p, 40f);
			Later(p, 8, () => Blast(p, at, 5f, s.stance > 0 ? 2.4f : 1.7f, Attack.Charged, Element, 6f));
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			if (s.stance > 0) {
				s.stance = 0;
				StanceEnd(p, s);
				return;
			}
			s.stance = 480;
			// s.stacks: the elements it took on, one bit each.
			s.stacks = 0;
			foreach (NPC n in Near(p.Center, 9f)) {
				Element found = ElementNPC.Of(n).aura;
				if (found is Element.Fire or Element.Water or Element.Ice or Element.Lightning) s.stacks |= 1 << (int)found;
			}
			if (C(p, 4)) s.stacks |= 1 << (int)Main.rand.Next(new[] { Element.Fire, Element.Water, Element.Ice, Element.Lightning });
			if (Took(s, Element.Water)) s.stance += 180;
			Blast(p, p.Center, 6f, 1.8f, Attack.Skill, Element, 6f);
			p.velocity.Y = -9f;
			Sound(SoundID.Item66, p.Center);
		}

		static bool Took(ArmState s, Element e) => (s.stacks & 1 << (int)e) != 0;

		public override void StanceEnd(Player p, ArmState s) {
			s.skill = Cool(p, SkillCooldown);
			p.fallStart = (int)(p.position.Y / 16f);
			p.AddBuff(BuffID.Featherfall, 90);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			float more = C(p, 2) && s.stance > 0 ? 1f + Math.Min(1f, 0.12f * ((480 - Math.Min(480, s.stance)) / 60)) : 1f;
			Vector2 at = Cursor(p, 40f);
			for (int i = 0; i < 5; i++) Later(p, 4 + i * 7, () => Blast(p, at + Main.rand.NextVector2Circular(20f, 20f), 7f, 1.1f * more, Attack.Burst, Element, 1f));
			if (s.stance <= 0) return;
			s.stance = 0;
			StanceEnd(p, s);
		}

		public override void HoldArm(Player p, ArmState s) {
			if (s.stance <= 0) return;
			if (Took(s, Element.Fire)) p.GetDamage(DamageClass.Generic) += 0.25f;
			if (Took(s, Element.Ice)) p.GetCritChance(DamageClass.Generic) += 15f;
			p.gravity = 0f;
			p.noFallDmg = true;
			p.fallStart = (int)(p.position.Y / 16f);
			float want = p.controlUp || p.controlJump ? -6f : p.controlDown ? 6f : 0f;
			p.velocity.Y = MathHelper.Lerp(p.velocity.Y, want, 0.18f);
			p.moveSpeed += 0.3f;
			p.runAcceleration *= 1.6f;
			if (Main.rand.NextBool(2)) Dust.NewDustPerfect(p.Bottom + new Vector2(Main.rand.NextFloat(-14f, 14f), 2f), DustID.GreenFairy, new Vector2(0f, 1.5f), 0, default, 0.9f).noGravity = true;
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			ArmState s = S(p);
			if (s.stance <= 0 || !Took(s, Element.Lightning) || s.time > 0) return;
			s.time = 12;
			Mana(p, 5);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.SoulofFlight, 20).AddIngredient(ItemID.ChlorophyteBar, 8).AddIngredient(ItemID.GiantHarpyFeather).AddTile(TileID.Bookcases).Register();
		}
	}
}
