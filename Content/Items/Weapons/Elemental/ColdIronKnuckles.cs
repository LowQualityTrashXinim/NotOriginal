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
	/// <summary>Ice gauntlets of a prison warden: punches faster than he can afford to, and gets it back with one blow.</summary>
	public class ColdIronKnuckles : ElementalArm
	{
		public override Element Element => Element.Ice;
		public override Grip Grip => Grip.Fists;
		protected override int Damage => 50;
		protected override int Speed => 12;
		protected override int Rarity => ItemRarityID.Pink;
		protected override float SkillCooldown => 14f;
		protected override float BurstCooldown => 14f;
		protected override int ChargedMana => 8;
		protected override float ChargedTime => 1.6f;

		bool Mercy(Player p, ArmState s) => s.time <= 0 && p.statLife < p.statLifeMax2 * 0.6f;

		protected override bool FreeCharge(Player p, ArmState s) => Mercy(p, s);
		protected override float Pace(Player p, ArmState s) => s.clock[4] > 0 ? 1.2f : 1f;

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			bool mercy = Mercy(p, s) || C(p, 1) && s.clock[1] > 0;
			s.clock[1] = 0;
			float mult = 1.7f * (mercy ? C(p, 1) ? 2.5f : 1.5f : 1f);
			p.velocity = new Vector2(aim.X * 7f, -8f);
			Swing(p, aim, SwingMode.Up, mult, Attack.Charged, 20, 1.4f, Element, true);
			Launch(p.Center + aim * 40f, 5f, 9f);
			if (!mercy) return;
			s.time = 300;
			E(p).Heal(p.statLifeMax2 * (C(p, 4) ? 0.35f : 0.2f));
			if (C(p, 4)) s.clock[4] = 240;
			if (C(p, 1) && s.stance > 0) s.stance += 180;
			if (C(p, 6)) Bolt(p, p.MountedCenter + aim * 20f, aim * 16f, mult * 0.8f, Attack.Charged, Element, Look.Icicle, Fly.Straight, pierce: 4, strong: true).Projectile.CritChance += 20;
			Sound(SoundID.Item28, p.Center);
		}

		protected override void Normal(Player p, ArmState s, Vector2 aim, int step) {
			base.Normal(p, s, aim, step);
			if (step == Combo - 1 && C(p, 1) && s.stance > 0) s.clock[1] = 150;
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			s.stance = 600;
			s.stacks = 0;
			p.velocity = aim * 14f;
			p.SetImmuneTimeForAllTypes(10);
			Blast(p, p.Center + aim * 30f, 4f, 1f, Attack.Skill, Element, 4f);
		}

		public override void StanceEnd(Player p, ArmState s) => s.stacks = 0;

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			float more = C(p, 2) ? 1f + 0.3f * s.stacks : 1f;
			for (int i = 0; i < 5; i++) { int k = i; Later(p, 4 + k * 6, () => Blast(p, p.MountedCenter + aim * (60f + k * 26f), 5f, 0.75f * more, Attack.Burst, Element, k == 4 ? 7f : 0f)); }
			Later(p, 44, () => Blast(p, p.MountedCenter + aim * 130f, 5f, 1.3f * more, Attack.Burst, Element, 3f));
		}

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			ArmState s = S(p);
			m.SourceDamage += 0.05f * s.stacks;
			if (s.stance > 0 && shot.kind == Attack.Normal && p.statLife > p.statLifeMax2 / 2) m.SourceDamage += 0.45f;
			if (shot.kind == Attack.Charged && C(p, 6)) m.CritDamage += 0.6f;
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			ArmState s = S(p);
			if (s.stance <= 0 || s.time2 > 0 || shot.kind != Attack.Normal || p.statLife <= p.statLifeMax2 / 2) return;
			s.time2 = 30;
			s.stacks = Math.Min(5, s.stacks + 1);
			p.statLife -= Math.Max(1, p.statLifeMax2 / 100);
		}

		public override (int, int) Gauge(Player p, ArmState s) => (s.stacks, s.stance > 0 ? 5 : 0);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<CogAlloy>(10).AddIngredient(ItemID.FrostCore).AddIngredient(ItemID.Chain, 15).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
