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
	/// <summary>Ice sword that heals: a sprite of frost keeps you going, and marked enemies give life back.</summary>
	public class Mendfrost : ElementalArm
	{
		public override Element Element => Element.Ice;
		public override Grip Grip => Grip.Sword;
		protected override int Damage => 13;
		protected override int Speed => 18;
		protected override int Rarity => ItemRarityID.Blue;
		protected override float SkillCooldown => 14f;
		protected override float BurstCooldown => 20f;

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			Swing(p, aim, SwingMode.Down, 0.9f, Attack.Charged, 12);
			Later(p, 12, () => { if (p.HeldItem.type == Type) Swing(p, aim, SwingMode.Up, 0.9f, Attack.Charged, 12); });
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			Blast(p, p.Center, 6f, 1.5f, Attack.Skill, Element);
			Summon<FrostSprite>(p, p.Center, Vector2.Zero, 0.4f, Attack.Skill);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Blast(p, p.Center, 16f, 2.6f, Attack.Burst, Element, 2f);
			foreach (NPC n in Near(p.Center, 16f)) {
				n.AddBuff(ModContent.BuffType<FrostTalisman>(), 720);
				n.GetGlobalNPC<Common.Systems.CardNPC>().enfeeble = 720;
			}
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			ArmState s = S(p);
			if (s.time > 0 || shot.kind is Attack.Skill or Attack.Burst) return;
			bool marked = target.HasBuff(ModContent.BuffType<FrostTalisman>()), sprite = Find<FrostSprite>(p) != null;
			if (!marked && !sprite) return;
			s.time = 30;
			if (marked && C(p, 1)) Cut(ref s.skill, 1f);
			E(p).Heal((sprite ? 1f + p.statLifeMax2 * 0.005f : 0f) + (marked ? p.statLifeMax2 * 0.01f : 0f));
		}

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			if (C(p, 2) && shot.kind is Attack.Normal or Attack.Charged && ElementNPC.Of(target).Has(Element.Ice)) m.SourceDamage += 0.2f;
		}

		public override bool LastChance(Player p, ArmState s) => C(p, 6) && Common.Utilities.Kit.LastStand(p, 0.5f, 180f);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Heartwood>(10).AddIngredient(ItemID.IceBlock, 40).AddIngredient(ItemID.Shiverthorn, 3).AddTile(TileID.Anvils).Register();
		}
	}
}
