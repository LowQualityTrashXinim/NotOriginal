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
	/// <summary>Water sword of a courtly schemer: a likeness takes the blow while the blade falls like rain.</summary>
	public class RaincourtBlade : ElementalArm
	{
		public override Element Element => Element.Water;
		public override Grip Grip => Grip.Sword;
		protected override int Damage => 58;
		protected override int Speed => 15;
		protected override int Rarity => ItemRarityID.Pink;
		protected override float SkillCooldown => 12f;
		protected override float BurstCooldown => 20f;

		protected override Element Infusion(Player p, ArmState s) => s.stance > 0 ? Element : Element.None;

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			p.velocity = aim * 12f;
			Swing(p, aim, SwingMode.Down, 1.4f, Attack.Charged, reach: 1.15f);
		}

		protected override void Normal(Player p, ArmState s, Vector2 aim, int step) {
			if (s.stance <= 0) {
				base.Normal(p, s, aim, step);
				return;
			}
			Swing(p, aim, step % 2 == 0 ? SwingMode.Down : SwingMode.Up, 1f, Attack.Normal, reach: 1.35f);
			if (!C(p, 6) || s.count[6] == 0) return;
			s.count[6] = 0;
			for (int i = -1; i <= 1; i += 2) {
				ArmBolt b = Bolt(p, p.MountedCenter + aim * 20f, aim.RotatedBy(i * 0.25f) * 16f, 2.2f, Attack.Normal, Element, Look.Crescent, Fly.Straight, pierce: -1);
				b.Projectile.scale = 2f;
				b.Projectile.timeLeft = 24;
			}
		}

		protected override float Pace(Player p, ArmState s) => (s.stance > 0 ? 1.2f : 1f) * (s.clock[4] > 0 ? 1.15f : 1f);

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			s.stance = 360;
			s.stacks = 2;
			s.count[6] = 1;
			s.clock[6] = 360;
			Summon<RainShade>(p, p.Center, Vector2.Zero, 0f, Attack.Skill);
			p.velocity = aim * 16f;
			p.SetImmuneTimeForAllTypes(16);
			Sound(SoundID.Item86, p.Center);
		}

		public override void StanceEnd(Player p, ArmState s) => s.stacks = 0;

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Summon<RainGarden>(p, Cursor(p, 30f), Vector2.Zero, 0f, Attack.Burst);
			if (C(p, 4)) s.clock[4] = 900;
		}

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			ArmState s = S(p);
			if (s.stance <= 0 || shot.kind != Attack.Normal) return;
			m.SourceDamage += 0.06f * s.stacks + (C(p, 2) && s.stacks >= 3 ? 0.2f : 0f) + (C(p, 1) && target.life < target.lifeMax / 2 ? 0.4f : 0f);
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			ArmState s = S(p);
			if (s.stance <= 0 || shot.kind != Attack.Normal || s.time > 0) return;
			s.time = 6;
			s.stacks = Math.Min(C(p, 2) ? 5 : 4, s.stacks + 1);
		}

		public override (int, int) Gauge(Player p, ArmState s) => (s.stacks, s.stance > 0 ? C(p, 2) ? 5 : 4 : 0);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.HallowedBar, 10).AddIngredient<SirenScale>(8).AddIngredient(ItemID.SoulofSight, 8).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
