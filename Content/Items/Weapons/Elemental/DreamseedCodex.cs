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
	/// <summary>Grass tome that links minds: hurt one dreamer with a reaction, and all of them feel it.</summary>
	public class DreamseedCodex : ElementalArm
	{
		public override Element Element => Element.Grass;
		public override Grip Grip => Grip.Tome;
		protected override int Damage => 63;
		protected override int Speed => 22;
		protected override int Rarity => ItemRarityID.Yellow;
		protected override float SkillCooldown => 6f;
		protected override float BurstCooldown => 15f;
		public override int Combo => 4;
		protected override int ChargedMana => 14;
		protected override float ChargedTime => 1.4f;

		protected override void Normal(Player p, ArmState s, Vector2 aim, int step) {
			Bolt(p, p.MountedCenter + aim * 16f, aim * 11f, step == 3 ? 1.4f : 1f, Attack.Normal, Element, Look.Leaf, Fly.Homing);
		}

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			Vector2 at = Cursor(p, 40f);
			Later(p, 10, () => Blast(p, at, 5f, 1.8f, Attack.Charged, Element, 3f));
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, down ? SkillCooldown + 2f : SkillCooldown);
			int power = Power(p);
			foreach (NPC n in Near(p.Center, down ? 45f : 10f)) n.GetGlobalNPC<ArmMarks>().Sow(p, 1500, power, Type);
			Blast(p, p.Center, 10f, 1.2f, Attack.Skill, Element, 1f);
			Sound(SoundID.Item29, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Summon<DreamShrine>(p, p.Center, Vector2.Zero, 0f, Attack.Burst);
			if (!C(p, 6)) return;
			s.count[6] = 6;
			s.clock[6] = 600;
		}

		public override void HoldArm(Player p, ArmState s) {
			if (!C(p, 4)) return;
			int seeded = Near(p.Center, 45f).FindAll(n => n.GetGlobalNPC<ArmMarks>().seed > 0).Count;
			if (seeded > 0) E(p).mastery += 80f + 20f * Math.Min(4, seeded);
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			ArmState s = S(p);
			if (s.count[6] <= 0 || s.time > 0 || shot.kind is not (Attack.Normal or Attack.Charged) || target.GetGlobalNPC<ArmMarks>().seed <= 0) return;
			s.time = 18;
			s.count[6]--;
			Arms.Blast(p, target.Center, 3f, shot, 2f + 0.004f * E(p).mastery, Element, Attack.Skill, 1f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.ChlorophyteBar, 12).AddIngredient(ItemID.JungleSpores, 15).AddIngredient(ItemID.SpellTome).AddTile(TileID.Bookcases).Register();
		}
	}
}
