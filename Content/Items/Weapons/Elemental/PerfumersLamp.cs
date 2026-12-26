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
	/// <summary>Grass spear of a perfumer: a lamp that drinks smoke and breathes it out as something sharper.</summary>
	public class PerfumersLamp : ElementalArm
	{
		public override Element Element => Element.Grass;
		public override Grip Grip => Grip.Spear;
		protected override int Damage => 92;
		protected override int Speed => 20;
		protected override int Rarity => ItemRarityID.Yellow;
		protected override float SkillCooldown => 12f;
		protected override float BurstCooldown => 14f;
		public override int Combo => 4;
		protected override int ChargedMana => 10;

		protected override Element Infusion(Player p, ArmState s) => s.clock[6] > 0 ? Element : Element.None;

		protected override void Charged(Player p, ArmState s, Vector2 aim) => Swing(p, aim, SwingMode.Up, 1.5f, Attack.Charged, reach: 1.1f);

		ScentLamp Lamp(Player p, Vector2 at) => Summon<ScentLamp>(p, at, Vector2.Zero, 0f, Attack.Skill);

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			Vector2 at = Cursor(p, 28f);
			Lamp(p, at);
			Blast(p, at, 5f, 1.3f, Attack.Skill, Element, 3f);
			Abide(p, s);
			Sound(SoundID.Item45, at);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			(Find<ScentLamp>(p) ?? Lamp(p, p.Center + aim * 80f)).rain = C(p, 4) ? 360 : 240;
			Abide(p, s);
			Sound(SoundID.Item29, p.Center);
		}

		void Abide(Player p, ArmState s) {
			if (!C(p, 6) || s.time > 0) return;
			s.time = 720;
			s.clock[6] = 300;
			s.count[6] = 4;
		}

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			if (ElementNPC.Of(target).burning > 0) m.SourceDamage += 0.25f;
			if (S(p).clock[6] > 0 && shot.kind is Attack.Normal or Attack.Charged) m.SourceDamage += 1f;
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			ArmState s = S(p);
			if (s.clock[6] <= 0 || s.count[6] <= 0 || shot.kind is not (Attack.Normal or Attack.Charged)) return;
			s.count[6]--;
			Find<ScentLamp>(p)?.Gather();
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BloomCore>(10).AddIngredient(ItemID.Ectoplasm, 8).AddIngredient(ItemID.Fireblossom, 6).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
