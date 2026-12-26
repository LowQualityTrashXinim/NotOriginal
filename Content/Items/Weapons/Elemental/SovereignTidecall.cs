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
	/// <summary>Water tome of a judge older than the court: weighs, and then passes a sentence of pure water.</summary>
	public class SovereignTidecall : ElementalArm
	{
		public override Element Element => Element.Water;
		public override Grip Grip => Grip.Tome;
		protected override int Damage => 255;
		protected override int Speed => 26;
		protected override int Rarity => ItemRarityID.Purple;
		protected override float SkillCooldown => 11f;
		protected override float BurstCooldown => 16f;
		public override int Combo => 3;
		protected override int ChargedMana => 30;
		protected override float ChargedTime => 1.0f;

		protected override void Normal(Player p, ArmState s, Vector2 aim, int step) => Bolt(p, p.MountedCenter + aim * 16f, aim * 13f, step == 2 ? 1.4f : 1f, Attack.Normal, Element, Look.Splash, Fly.Homing, 2f, 0.3f);

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			TideStream t = Summon<TideStream>(p, p.Center, Vector2.Zero, 0f, Attack.Charged);
			t.mult = 0.38f;
			t.reach = 46f;
			int extra = 30 * s.charges;
			s.charges = 0;
			t.Projectile.timeLeft = 150 + extra;
			s.time = 150 + extra;
			Sound(SoundID.Item84, p.Center);
		}

		public override bool CanUseItem(Player player) => S(player).time <= 0 && base.CanUseItem(player);

		void Drops(Player p, Vector2 at, int n) {
			for (int i = 0; i < n; i++) Summon<SourceDrop>(p, at, Main.rand.NextVector2CircularEdge(6f, 6f), 0f, Attack.Skill, one: false);
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			Vector2 at = Cursor(p, 40f);
			Blast(p, at, 6f, 2.2f, Attack.Skill, Element, 4f);
			for (int i = 0; i < 30; i++) Dust.NewDustPerfect(at + new Vector2(Main.rand.NextFloat(-50f, 50f), -Main.rand.NextFloat(200f)), DustID.DungeonWater, new Vector2(0f, 7f), 0, default, 1.5f).noGravity = true;
			Drops(p, at, 3);
			Sound(SoundID.Item86, at);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Blast(p, p.Center, 12f, 2.8f, Attack.Burst, Element, 6f);
			for (int i = 0; i < 2; i++) { int k = i; Later(p, 40 + k * 25, () => Blast(p, p.Center + new Vector2(k == 0 ? -120f : 120f, 0f), 8f, 1.5f, Attack.Burst, Element, 3f)); }
			Drops(p, p.Center, 6);
			Sound(SoundID.Item88, p.Center);
		}

		// s.stacks: Heirlooms; s.time2: how long they last.
		int Heirlooms(Player p, ArmState s) => Math.Min(3, (s.time2 > 0 ? s.stacks : 0) + (C(p, 1) ? 1 : 0));

		public override void AnyReaction(Player p, ArmState s, Reaction r, Element with, NPC target) {
			bool water = r is Reaction.Vaporize or Reaction.Freeze or Reaction.Electrocharge or Reaction.Bloom || with == Element.Water && r is Reaction.Swirl or Reaction.Crystallize;
			if (!water) return;
			s.stacks = s.time2 > 0 ? Math.Min(3, s.stacks + 1) : 1;
			s.time2 = 1800;
		}

		public override void HoldArm(Player p, ArmState s) {
			float life = p.statLife / (float)p.statLifeMax2;
			E(p).element[(int)Element] += MathHelper.Clamp((life - 0.3f) / 0.7f, 0f, 1f) * 0.25f;
			if (C(p, 4) && s.clock[4] <= 0 && s.count[3] < p.statLife) {
				s.clock[4] = 240;
				Drops(p, p.Center, 1);
			}
			s.count[3] = p.statLife; // life last tick; nothing else uses the third counter
			if (s.time <= 0) return;
			p.velocity.X *= 0.92f;
			if (life > 0.5f && s.time % 30 == 0) p.statLife -= Math.Max(1, p.statLifeMax2 / 100);
			if (!C(p, 6) || s.time % 90 != 0) return;
			if (s.charges > 0 && Find<TideStream>(p) is { } t) {
				t.Projectile.timeLeft += 30 * s.charges;
				s.time += 30 * s.charges;
				s.charges = 0;
			}
			foreach (int i in new[] { -1, 1 }) Bolt(p, p.MountedCenter, Aim(p).RotatedBy(i * 0.5f) * 14f, 0.9f, Attack.Charged, Element, Look.Splash, Fly.Homing, 3f, 0.4f);
		}

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			if (shot.kind != Attack.Charged) return;
			int n = Heirlooms(p, S(p));
			m.SourceDamage += n switch { 0 => 0f, 1 => 0.1f, 2 => 0.25f, _ => 0.6f };
			if (C(p, 2)) m.CritDamage += 0.14f * n;
		}

		public override (int, int) Gauge(Player p, ArmState s) => (Heirlooms(p, s), 3);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<OriginFragment>(12).AddIngredient(ItemID.LunarBar, 12).AddIngredient(ItemID.SpellTome).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
