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
	/// <summary>Stone greatsword for a loud and cheerful brute: saves up strength and spends it all in one go.</summary>
	public class OnisCudgel : ElementalArm
	{
		public override Element Element => Element.Stone;
		public override Grip Grip => Grip.Greatsword;
		protected override int Damage => 60;
		protected override int Speed => 32;
		protected override int Rarity => ItemRarityID.LightPurple;
		protected override float SkillCooldown => 10f;
		protected override float BurstCooldown => 18f;
		public override int Combo => 4;
		protected override int ChargedMana => 10;
		protected override float ChargedTime => 1.2f;

		protected override Element Infusion(Player p, ArmState s) => s.stance > 0 ? Element : Element.None;

		protected override float Pace(Player p, ArmState s) => s.stance > 0 ? 1.15f : 1f;
		protected override float ChargedPace(Player p, ArmState s) => s.stacks > 0 ? 0.6f : ChargedTime;
		protected override bool FreeCharge(Player p, ArmState s) => s.stacks > 0;

		static void Gain(ArmState s, int n) => s.stacks = Math.Min(5, s.stacks + n);

		protected override void Normal(Player p, ArmState s, Vector2 aim, int step) {
			base.Normal(p, s, aim, step);
			if (step == 1) Gain(s, 1);
			else if (step == 3) Gain(s, 2);
			else if (s.stance > 0) Gain(s, 1);
		}

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			if (s.stacks <= 0) {
				Swing(p, aim, SwingMode.Down, 1.1f, Attack.Charged);
				return;
			}
			if (!C(p, 6) || Main.rand.NextBool()) s.stacks--;
			s.charges ^= 1; // which way the next blow goes
			Swing(p, aim, s.charges == 0 ? SwingMode.Down : SwingMode.Up, s.stacks == 0 ? 2.1f : 1.3f, Attack.Charged, reach: 1.1f);
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			Summon<StrawBull>(p, p.MountedCenter - Vector2.UnitY * 10f, aim * 12f - Vector2.UnitY * 3f, 0f, Attack.Skill);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			s.stance = 660;
			Blast(p, p.Center, 6f, 1f, Attack.Burst, Element, 7f);
			if (C(p, 1)) {
				Gain(s, 2);
				for (int i = 0; i < 3; i++) Later(p, 60 + i * 30, () => Gain(s, 1));
			}
			if (C(p, 2)) {
				Cut(ref s.skill, 5f);
				Mana(p, 40);
			}
			Sound(SoundID.Roar, p.Center);
		}

		public override void HoldArm(Player p, ArmState s) {
			if (s.stance > 0) p.endurance -= 0.1f;
		}

		public override void StanceEnd(Player p, ArmState s) {
			if (C(p, 4)) E(p).Rally(0.2f, 10f);
		}

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			if (shot.kind == Attack.Charged) m.SourceDamage.Flat += p.statDefense * 0.4f;
			if (S(p).stance > 0 && shot.kind is Attack.Normal or Attack.Charged or Attack.Plunge) m.SourceDamage.Flat += p.statDefense * 0.6f;
			if (shot.kind == Attack.Charged && C(p, 6)) m.CritDamage += 0.5f;
		}

		public override (int, int) Gauge(Player p, ArmState s) => (s.stacks, 5);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<ValorShard>(10).AddIngredient(ItemID.SoulofLight, 8).AddIngredient(ItemID.StoneBlock, 150).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
