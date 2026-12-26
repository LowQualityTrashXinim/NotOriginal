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
	/// <summary>Water tome for a surfer: rides a wave with a shark in it, and the shark is hungry.</summary>
	public class SharkwakeAlmanac : ElementalArm
	{
		public override Element Element => Element.Water;
		public override Grip Grip => Grip.Tome;
		protected override int Damage => 92;
		protected override int Speed => 20;
		protected override int Rarity => ItemRarityID.Yellow;
		protected override float SkillCooldown => 10f;
		protected override float BurstCooldown => 15f;
		public override int Combo => 3;
		protected override int ChargedMana => 12;
		protected override float ChargedTime => 1.4f;

		protected override void Normal(Player p, ArmState s, Vector2 aim, int step) {
			if (s.stance <= 0) {
				Bolt(p, p.MountedCenter + aim * 16f, aim * 13f, step == 2 ? 1.3f : 1f, Attack.Normal, Element, Look.Splash, Fly.Straight, 1.5f, 0.3f);
				return;
			}
			NPC prey = Near(p.Center, 14f) is { Count: > 0 } near ? near[0] : null;
			if (prey == null) return;
			bool great = s.stacks >= 3;
			float mult = great ? 5.5f : 1f + 0.7f * s.stacks;
			if (great && (C(p, 1) && s.count[1] == 0 || C(p, 6))) mult += 2.5f;
			if (great) {
				s.count[1] = 1;
				s.clock[1] = 900;
				s.stacks = 0;
				if (C(p, 4)) Mana(p, 40);
			}
			p.velocity = (prey.Center - p.Center).SafeNormalize(aim) * 13f;
			p.SetImmuneTimeForAllTypes(12);
			Vector2 at = prey.Center;
			int id = prey.whoAmI;
			Later(p, 7, () => {
				Blast(p, at, great ? 6f : 3.5f, mult, Attack.Normal, Element, great ? 7f : 3f);
				if (!great) return;
				Sound(SoundID.Item14, at);
				var others = Near(at, 35f, id);
				for (int i = 0; i < Math.Min(4, others.Count); i++) Bolt(p, at, Main.rand.NextVector2CircularEdge(10f, 10f), 1.5f, Attack.Normal, Element, Look.Splash, Fly.Homing).prey = others[i];
			});
		}

		protected override void Charged(Player p, ArmState s, Vector2 aim) => Bolt(p, p.MountedCenter + aim * 16f, aim * 9f - Vector2.UnitY * 4f, 0.3f, Attack.Charged, Element, Look.Splash, Fly.Lob, 5f, 1.8f, strong: true).Projectile.scale = 1.6f;

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			s.stance = 480;
			s.stacks = C(p, 2) ? 2 : 0;
			s.count[1] = 0;
			p.velocity = aim * 12f;
			Sound(SoundID.Splash, p.Center);
		}

		public override void HoldArm(Player p, ArmState s) {
			if (s.stance <= 0) return;
			p.waterWalk = true;
			p.moveSpeed += 0.8f;
			p.maxRunSpeed += 5f;
			p.accRunSpeed += 5f;
			p.runAcceleration *= 2.5f;
			p.jumpSpeedBoost += 2.5f;
			p.noFallDmg = true;
			if (Main.rand.NextBool(2)) Dust.NewDustPerfect(p.Bottom, DustID.DungeonWater, new Vector2(-p.velocity.X * 0.3f, -1.5f), 0, default, 1.6f).noGravity = true;
			if (s.time > 0) return;
			foreach (NPC n in Near(p.Center, 8f)) {
				if (!n.Hitbox.Intersects(Terraria.Utils.CenteredRectangle(p.Center, new Vector2(70f, 80f)))) continue;
				s.time = 30;
				s.stacks = Math.Min(3, s.stacks + 1);
				p.SetImmuneTimeForAllTypes(20);
				Blast(p, n.Center, 1.5f, 0.4f, Attack.Skill, Element, 0f);
				break;
			}
		}

		public override void StanceEnd(Player p, ArmState s) => s.stacks = 0;

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			ArmBolt b = Bolt(p, p.MountedCenter + aim * 20f, aim * 10f, 0.4f, Attack.Burst, Element, Look.Splash, Fly.Homing, 7f, C(p, 4) ? 9f : 5.2f, strong: true);
			b.Projectile.scale = 3f;
			b.Projectile.Resize(48, 48);
			b.Projectile.tileCollide = false;
			Sound(SoundID.Item84, p.Center);
		}

		public override (int, int) Gauge(Player p, ArmState s) => (s.stacks, s.stance > 0 ? 3 : 0);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<TempestFin>(8).AddIngredient(ItemID.SharkFin, 8).AddIngredient(ItemID.BeetleHusk, 5).AddIngredient(ItemID.SpellTome).AddTile(TileID.Bookcases).Register();
		}
	}
}
