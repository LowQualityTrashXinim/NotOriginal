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
	/// <summary>Fire tome that throws crackers: everything bounces, bursts and leaves more behind.</summary>
	public class PopcrackerPrimer : ElementalArm
	{
		public override Element Element => Element.Fire;
		public override Grip Grip => Grip.Tome;
		protected override int Damage => 20;
		protected override int Speed => 28;
		protected override int Rarity => ItemRarityID.Orange;
		protected override float SkillCooldown => 12f;
		protected override float BurstCooldown => 16f;
		public override int Combo => 3;
		protected override int ChargedMana => 16;
		protected override float ChargedTime => 1.5f;

		protected override void Normal(Player p, ArmState s, Vector2 aim, int step) => Bolt(p, p.MountedCenter + aim * 16f, aim * 10f - Vector2.UnitY * 2f, 0.6f, Attack.Normal, Element, Look.Cracker, Fly.Lob, 2.5f, step == 2 ? 1.1f : 0.8f);

		protected override bool FreeCharge(Player p, ArmState s) => s.stacks > 0;

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			float mult = s.stacks > 0 ? 3f : 2f;
			s.stacks = 0;
			Vector2 at = Cursor(p, 40f);
			for (int i = 0; i < 16; i++) Dust.NewDustPerfect(at + Main.rand.NextVector2CircularEdge(60f, 60f), DustID.Torch, Vector2.Zero, 0, default, 1.4f).noGravity = true;
			Later(p, 14, () => Blast(p, at, 5f, mult, Attack.Charged, Element, 7f));
		}

		public override int Charges => 2;

		public override void HoldArm(Player p, ArmState s) {
			if (C(p, 6) && Find<PopStorm>(p) != null) {
				E(p).element[(int)Element] += 0.15f;
				p.manaRegenBonus += 40;
			}
			if (s.stacks > 0 && Main.rand.NextBool(6)) Dust.NewDustPerfect(p.Center + Main.rand.NextVector2Circular(16f, 24f), DustID.GoldFlame, -Vector2.UnitY).noGravity = true;
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			Spend(p, s);
			Summon<BounceCracker>(p, p.MountedCenter, aim * 8f - Vector2.UnitY * 3f, 0f, Attack.Skill, one: false);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Summon<PopStorm>(p, p.Center, Vector2.Zero, 0f, Attack.Burst);
			if (C(p, 4)) Later(p, 480, () => Blast(p, p.Center, 11f, 3.5f, Attack.Burst, Element, 8f));
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			if (shot.kind is Attack.Normal or Attack.Skill && Main.rand.NextBool()) S(p).stacks = 1;
			if (C(p, 1) && shot.kind is Attack.Normal or Attack.Charged && C(p, 1) && Main.rand.NextBool(4)) Arms.Blast(p, target.Center + Main.rand.NextVector2Circular(20f, 20f), 2.5f, shot, 0.6f, Element, Attack.Skill, 2f, strong: false);
			if (C(p, 2) && shot.kind == Attack.Skill) ElementNPC.Of(target).brittle = Math.Max(ElementNPC.Of(target).brittle, 240);
		}

		public override (int, int) Gauge(Player p, ArmState s) => (s.stacks, 1);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<WatchersIris>(8).AddIngredient(ItemID.Grenade, 30).AddIngredient(ItemID.Fireblossom, 4).AddIngredient(ItemID.Book).AddTile(TileID.Bookcases).Register();
		}
	}
}
