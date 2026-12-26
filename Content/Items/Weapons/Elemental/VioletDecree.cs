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
	/// <summary>Lightning sword that marks a spot and blinks to it.</summary>
	public class VioletDecree : ElementalArm
	{
		public override Element Element => Element.Lightning;
		public override Grip Grip => Grip.Sword;
		protected override int Damage => 28;
		protected override int Speed => 16;
		protected override int Rarity => ItemRarityID.Orange;
		protected override float SkillCooldown => 8f;
		protected override float BurstCooldown => 14f;

		protected override Element Infusion(Player p, ArmState s) => s.stance > 0 ? Element : Element.None;

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			if (Find<StarMark>(p) is { } mark) {
				Vector2 at = mark.Projectile.Center;
				for (int i = 0; i < 4; i++) Later(p, i * 5, () => Blast(p, at, 6f, 0.65f, Attack.Skill, Element, 1f));
				mark.Projectile.Kill();
			}
			Six(p, s);
			Swing(p, aim, SwingMode.Down, 1f, Attack.Charged, 10);
			Later(p, 10, () => { if (p.HeldItem.type == Type) Swing(p, aim, SwingMode.Up, 1f, Attack.Charged, 10); });
		}

		protected override bool SkillReady(Player p, ArmState s) => s.skill <= 0 || Find<StarMark>(p) != null;

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			Six(p, s);
			if (Find<StarMark>(p) is not { } mark) {
				s.skill = Cool(p, SkillCooldown);
				// The last open spot on the way to the cursor, so a blink never ends inside a wall.
				Vector2 want = Cursor(p, 30f) - p.Size / 2f, at = p.position;
				for (float t = 0f; t <= 1f; t += 0.04f) {
					Vector2 spot = Vector2.Lerp(p.position, want, t);
					if (Collision.SolidCollision(spot, p.width, p.height)) break;
					at = spot;
				}
				Summon<StarMark>(p, at + p.Size / 2f, Vector2.Zero, 0f, Attack.Skill);
				Blast(p, at + p.Size / 2f, 4f, 0.8f, Attack.Skill, Element);
				return;
			}
			Vector2 to = mark.Projectile.Center, from = p.Center;
			mark.Projectile.Kill();
			p.Teleport(to - p.Size / 2f, TeleportationStyleID.DebugTeleport);
			p.velocity = Vector2.Zero;
			p.SetImmuneTimeForAllTypes(20);
			for (int i = 0; i < 24; i++) Dust.NewDustPerfect(Vector2.Lerp(from, to, i / 24f), DustID.WitherLightning, Vector2.Zero).noGravity = true;
			Sound(SoundID.Item94, to);
			Blast(p, to, 6f, 2.2f, Attack.Skill, Element, 6f);
			if (C(p, 1)) Blast(p, from, 5f, 0.7f, Attack.Skill, Element, 4f);
			s.stance = 300;
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Six(p, s);
			p.SetImmuneTimeForAllTypes(60);
			s.time2 = 480;
			for (int i = 0; i < 8; i++) Later(p, 6 + i * 6, () => {
				float a = Main.rand.NextFloat(MathHelper.TwoPi);
				Blast(p, p.Center + a.ToRotationVector2() * 60f, 6f, 0.55f, Attack.Burst, Element, 0f);
			});
			Later(p, 60, () => Blast(p, p.Center, 9f, 2.8f, Attack.Burst, Element, 8f));
		}

		public override void HoldArm(Player p, ArmState s) {
			if (s.time2 > 0) p.GetCritChance(DamageClass.Generic) += 15f;
			if (s.clock[4] > 0) p.GetDamage(DamageClass.Generic) += 0.2f;
			E(p).element[(int)Element] += 0.08f * s.count[6];
		}

		void Six(Player p, ArmState s) {
			if (!C(p, 6)) return;
			s.count[6] = Math.Min(4, s.count[6] + 1);
			s.clock[6] = 480;
		}

		public override void AnyReaction(Player p, ArmState s, Reaction r, Element with, NPC target) {
			if (C(p, 4) && r is Reaction.Overload or Reaction.Superconduct or Reaction.Electrocharge or Reaction.Quicken) s.clock[4] = 600;
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			if (C(p, 2) && ElementNPC.Of(target).Has(Element) && Main.rand.NextFloat() < 0.3f) Mana(p, 6);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<CursedMarrow>(10).AddIngredient(ItemID.Amethyst, 10).AddIngredient(ItemID.Wire, 20).AddTile(TileID.Anvils).Register();
		}
	}
}
