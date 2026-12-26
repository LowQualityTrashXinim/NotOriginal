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
	/// <summary>Water bow that turns into a pair of blades. Marks enemies with a riptide and rips it open.</summary>
	public class TwoFacedTide : ElementalArm
	{
		public override Element Element => Element.Water;
		public override Grip Grip => Grip.Bow;
		protected override int Damage => 62;
		protected override int Speed => 17;
		protected override int Rarity => ItemRarityID.Yellow;
		protected override float SkillCooldown => 6f;
		protected override float BurstCooldown => 16f;
		public override int Combo => 6;
		protected override float ChargedTime => 2.2f;

		protected override Element Infusion(Player p, ArmState s) => s.stance > 0 ? Element : Element.None;

		public override void HoldArm(Player p, ArmState s) {
			bool blades = s.stance > 0;
			p.HeldItem.noUseGraphic = blades;
			p.HeldItem.UseSound = blades ? SoundID.Item1 : SoundID.Item5;
			if (!C(p, 4) || s.time2 > 0) return;
			s.time2 = 240;
			foreach (NPC n in Near(p.Center, 40f)) if (n.HasBuff(ModContent.BuffType<Riptide>())) Blast(p, n.Center, 5f, 0.6f, Attack.Skill, Element, 1f);
		}

		protected override void Normal(Player p, ArmState s, Vector2 aim, int step) {
			if (s.stance <= 0) {
				base.Normal(p, s, aim, step);
				return;
			}
			Blades(p, aim, step % 2 == 0, step == 5 ? 1.5f : 0.95f, Attack.Normal);
		}

		// Both halves of the bow at once, one up and one down.
		void Blades(Player p, Vector2 aim, bool down, float mult, Attack kind, int time = 0) {
			Swing(p, aim, down ? SwingMode.Down : SwingMode.Up, mult * 0.6f, kind, time, 1.1f);
			Swing(p, aim, down ? SwingMode.Up : SwingMode.Down, mult * 0.6f, kind, time, 1.1f);
		}

		public override Texture2D SwingSprite => ModContent.Request<Texture2D>(Texture + "Blade", ReLogic.Content.AssetRequestMode.ImmediateLoad).Value;

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			if (s.stance <= 0) base.Charged(p, s, aim);
			else Blades(p, aim, true, 2.4f, Attack.Charged);
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			if (s.stance > 0) {
				int spent = 900 - s.stance;
				s.stance = 0;
				s.skill = Rest(p, s, spent);
				return;
			}
			s.stance = 900;
			Blast(p, p.Center, 6f, 1.5f, Attack.Skill, Element, 6f);
			Sound(SoundID.Item88, p.Center);
		}

		public override void StanceEnd(Player p, ArmState s) => s.skill = Rest(p, s, 900);

		int Rest(Player p, ArmState s, int spent) {
			bool free = s.count[6] > 0;
			s.count[6] = 0;
			return free ? 0 : Cool(p, SkillCooldown) + (C(p, 1) ? spent * 6 / 10 : spent);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			if (s.stance <= 0) {
				Bolt(p, p.MountedCenter + aim * 20f, aim * 17f, 0.6f, Attack.Burst, Element, Look.Arrow, Fly.Straight, 7f, 3.8f, strong: true);
				return;
			}
			Blast(p, p.Center, 10f, 4.6f, Attack.Burst, Element, 8f);
			if (C(p, 6)) s.count[6] = 1;
			int riptide = ModContent.BuffType<Riptide>();
			foreach (NPC n in Near(p.Center, 14f)) {
				if (!n.HasBuff(riptide)) continue;
				n.DelBuff(n.FindBuffIndex(riptide));
				Vector2 at = n.Center;
				Later(p, 10, () => Blast(p, at, 6f, 1.5f, Attack.Burst, Element, 2f));
			}
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			ArmState s = S(p);
			int riptide = ModContent.BuffType<Riptide>();
			bool marked = target.HasBuff(riptide), blades = s.stance > 0;
			if (marked && target.life <= 0 && C(p, 2)) {
				Mana(p, 20);
				Cut(ref s.burst, 1f);
			}
			if (marked && blades && shot.kind is Attack.Normal or Attack.Charged && s.time <= 0 && marked) {
				s.time = 30;
				Arms.Blast(p, target.Center, 5f, shot, 0.6f, Element, Attack.Skill, 1f);
			}
			if (!blades && shot.kind is Attack.Charged or Attack.Burst || blades && hit.Crit) target.AddBuff(riptide, 1080);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<TempestFin>(12).AddIngredient(ItemID.SharkFin, 5).AddIngredient(ItemID.ChlorophyteBar, 8).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
