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
	/// <summary>Ice bow for one perfect shot at a time. Each arrow blooms where it lands.</summary>
	public class Frostlotus : ElementalArm
	{
		public override Element Element => Element.Ice;
		public override Grip Grip => Grip.Bow;
		protected override int Damage => 300;
		protected override int Speed => 20;
		protected override int Rarity => ItemRarityID.Purple;
		protected override float SkillCooldown => 10f;
		protected override float BurstCooldown => 18f;
		public override int Combo => 6;
		protected override int ChargedMana => 20;
		protected override float ChargedTime => 2.6f;

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			float crit = s.time2 > 0 ? 20f : 0f;
			ArmBolt b = Bolt(p, p.MountedCenter + aim * 20f, aim * 21f, 1.8f, Attack.Charged, Element, Look.Arrow, Fly.Straight, 7f, 2.5f, strong: true);
			b.Projectile.CritChance += (int)crit;
			b.Projectile.scale = 1.3f;
			s.time2 = 300;
			s.clock[6] = 0;
			Sound(SoundID.Item28, p.Center);
		}

		public override int Charges => C(Main.LocalPlayer, 2) ? 3 : 2;

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			Spend(p, s);
			if (C(p, 6)) s.clock[6] = 1800;
			Summon<IceLotus>(p, p.Center, Vector2.Zero, 0f, Attack.Skill, one: false);
			Blast(p, p.Center, 5f, 1f, Attack.Skill, Element, 6f);
			p.velocity = new Vector2(-Math.Sign(aim.X) * 14f, -4f);
			p.SetImmuneTimeForAllTypes(16);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Summon<FrostPearl>(p, p.Center - new Vector2(0f, 190f), Vector2.Zero, 0f, Attack.Burst);
			Sound(SoundID.Item29, p.Center);
		}

		public override void HoldArm(Player p, ArmState s) {
			if (Find<FrostPearl>(p) is { } pearl && p.Distance(pearl.Projectile.Center) < FrostPearl.Radius * 16f) {
				E(p).element[(int)Element.Ice] += 0.2f;
				if (C(p, 4)) p.GetDamage(DamageClass.Generic) += 0.2f;
			}
		}

		protected override float ChargedPace(Player p, ArmState s) => s.clock[6] > 0 ? 1f : ChargedTime;

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			if (shot.kind != Attack.Charged || !C(p, 1)) return;
			Weaken(target, Element, 360);
			Mana(p, 6);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Godspark>(8).AddIngredient(ItemID.FrostCore, 3).AddIngredient<RimeShard>(10).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
