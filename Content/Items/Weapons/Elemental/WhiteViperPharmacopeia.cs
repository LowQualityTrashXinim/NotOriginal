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
	/// <summary>Grass tome of a doctor and his snake: shields, small cures, and a bite for whatever interrupts.</summary>
	public class WhiteViperPharmacopeia : ElementalArm
	{
		public override Element Element => Element.Grass;
		public override Grip Grip => Grip.Tome;
		protected override int Damage => 26;
		protected override int Speed => 24;
		protected override int Rarity => ItemRarityID.Orange;
		protected override float SkillCooldown => 10f;
		protected override float BurstCooldown => 20f;
		public override int Combo => 4;
		protected override int ChargedMana => 12;
		protected override float ChargedTime => 1.4f;

		protected override void Normal(Player p, ArmState s, Vector2 aim, int step) => Bolt(p, p.MountedCenter + aim * 16f, aim * 11f, step == 3 ? 1.4f : 1f, Attack.Normal, Element, Look.Leaf, Fly.Homing);

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			Vector2 at = Cursor(p, 40f);
			Later(p, 10, () => Blast(p, at, 5f, 1.7f, Attack.Charged, Element, 5f));
		}

		protected override bool SkillReady(Player p, ArmState s) => s.skill <= 0 || C(p, 1) && s.clock[1] <= 0;

		// The second charge of the first constellation has a timer of its own.
		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			if (s.skill <= 0) s.skill = Cool(p, SkillCooldown);
			else s.clock[1] = Cool(p, SkillCooldown);
			Summon<PaleViper>(p, p.MountedCenter, aim * 10f, 1.1f, Attack.Skill, one: false);
			Sound(SoundID.Item17, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Summon<RemedyVeil>(p, p.Center, Vector2.Zero, 0f, Attack.Burst);
			if (C(p, 4)) E(p).Inspire(80f, 15f);
			Sound(SoundID.Item29, p.Center);
		}

		public override void HoldArm(Player p, ArmState s) {
			if (p.statLife > p.statLifeMax2 / 2) E(p).element[(int)Element.Grass] += 0.2f;
			else E(p).healing += 0.2f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Thornhide>(8).AddIngredient(ItemID.Stinger, 8).AddIngredient(ItemID.Book).AddTile(TileID.Bookcases).Register();
		}
	}
}
