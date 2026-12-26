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
	/// <summary>Wind fan of an old immortal: leaps from cloud to cloud, and comes down hard.</summary>
	public class CloudcraneFan : ElementalArm
	{
		public override Element Element => Element.Wind;
		public override Grip Grip => Grip.Tome;
		protected override int Damage => 88;
		protected override int Speed => 22;
		protected override int Rarity => ItemRarityID.Yellow;
		protected override float SkillCooldown => 12f;
		protected override float BurstCooldown => 18f;
		public override int Combo => 4;
		protected override int ChargedMana => 10;
		protected override float ChargedTime => 1.3f;

		protected override bool CanPlunge => true;

		// s.stacks: leaps made; s.time: the window for the next one or the plunge.
		protected override bool SkillReady(Player p, ArmState s) => s.skill <= 0 || s.stacks is > 0 and < 3 && s.time > 0 || C(p, 1) && s.clock[1] <= 0 || s.clock[6] > 0 && s.count[6] > 0;

		protected override void Normal(Player p, ArmState s, Vector2 aim, int step) => Bolt(p, p.MountedCenter + aim * 20f, aim * 13f, step == 3 ? 1.4f : 1f, Attack.Normal, Element, Look.Crescent, Fly.Straight, pierce: 2).Projectile.scale = 1.4f;

		protected override void Charged(Player p, ArmState s, Vector2 aim) => Bolt(p, p.MountedCenter + aim * 20f, aim * 12f, 1.5f, Attack.Charged, Element, Look.Splash, Fly.Homing, strong: true);

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			bool next = s.stacks is > 0 and < 3 && s.time > 0;
			if (!next) {
				s.stacks = 0;
				if (s.clock[6] > 0 && s.count[6] > 0) s.count[6]--;
				else if (s.skill <= 0) s.skill = Cool(p, SkillCooldown);
				else s.clock[1] = Cool(p, SkillCooldown);
			}
			s.stacks++;
			s.time = 240;
			p.velocity = new Vector2(aim.X * 9f, Math.Min(-11f, aim.Y * 14f));
			p.fallStart = (int)(p.position.Y / 16f);
			Blast(p, p.Bottom, 3.5f, 0.5f, Attack.Skill, Element, 2f);
			if (C(p, 2)) s.clock[2] = 900;
			Sound(SoundID.Item32, p.Center);
		}

		public override void HoldArm(Player p, ArmState s) {
			if (s.time <= 0) s.stacks = 0;
			else p.noFallDmg = true;
			if (s.clock[2] > 0) p.GetDamage(DamageClass.Generic) += 0.2f;
		}

		public override void Land(Player p) {
			ArmState s = S(p);
			int leaps = s.stacks;
			s.stacks = s.time = 0;
			if (leaps == 0) {
				Slam(p, 6f, 2f);
				return;
			}
			s.count[4] = leaps;
			s.clock[4] = 20;
			Slam(p, 5f + 2f * leaps, leaps switch { 1 => 2.6f, 2 => 3.4f, _ => 4.5f });
			if (C(p, 4) && s.time2 <= 0) {
				s.time2 = 300;
				E(p).Heal(p.statLifeMax2 * 0.03f * leaps);
			}
			Sound(SoundID.Item66, p.Bottom);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Blast(p, p.Center, 9f, 2f, Attack.Burst, Element, 6f);
			E(p).Heal(p.statLifeMax2 * 0.1f);
			Summon<StarCrane>(p, p.Center, Vector2.Zero, 0f, Attack.Burst);
			if (!C(p, 6)) return;
			s.count[6] = 8;
			s.clock[6] = 960;
		}

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			if (shot.kind == Attack.Plunge && C(p, 6)) m.CritDamage += 0.2f * S(p).count[4];
		}

		public override (int, int) Gauge(Player p, ArmState s) => (s.stacks, 3);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<StarlitPlume>(10).AddIngredient(ItemID.SoulofFlight, 15).AddIngredient(ItemID.GiantHarpyFeather).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
