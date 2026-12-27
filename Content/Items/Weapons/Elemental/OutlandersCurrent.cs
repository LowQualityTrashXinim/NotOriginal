using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using NotOriginal.Content.Buffs.Elements;
using NotOriginal.Content.Projectiles.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	/// <summary>Water sword of someone who asked every spring they passed the same question.</summary>
	public class OutlandersCurrent : ElementalArm
	{
		public override Element Element => Element.Water;
		public override Grip Grip => Grip.Sword;
		public override ArmStyle Style => ArmStyle.Charger;
		protected override int Speed => 18;
		protected override float SkillCooldown => 11f;
		protected override float BurstCooldown => 17f;

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			Swing(p, aim, SwingMode.Down, 0.9f, Attack.Charged, 12);
			Later(p, 12, () => { if (p.HeldItem.type == Type) Swing(p, aim, SwingMode.Up, 0.9f, Attack.Charged, 12); });
		}
		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			int paid = 0;
			for (int i = 0; i < 8; i++) Later(p, i * 10, () => {
				int cost = p.statLifeMax2 / 100;
				bool rich = p.statLife > p.statLifeMax2 / 2;
				if (rich) {
					p.statLife -= cost;
					paid += cost;
				}
				Bolt(p, p.MountedCenter + Aim(p) * 20f, Aim(p) * 16f, rich ? 0.64f : 0.32f, Attack.Skill, Element, Look.Splash, Fly.Homing);
			});
			Later(p, 90, () => {
				Bolt(p, p.MountedCenter + Aim(p) * 20f, Aim(p) * 18f, 2f, Attack.Skill, Element, Look.Crescent, Fly.Straight, pierce: 4, strong: true).Projectile.scale = 2.4f;
				if (paid > 0) p.GetModPlayer<Common.Players.StylePlayer>().Mend(paid, 6f);
				if (C(p, 4)) E(p).Shield(p.statLifeMax2 / 10, 600);
				Sound(SoundID.Item84, p.Center);
			});
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Summon<SlowBubble>(p, p.Center, Vector2.Zero, 0f, Attack.Burst);
			Sound(SoundID.Item85, p.Center);
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			ArmState s = S(p);
			if (shot.kind != Attack.Skill || s.time > 0) return;
			s.time = 20;
			if (C(p, 1)) Mana(p, 6);
			if (C(p, 6)) E(p).Heal(p.statLifeMax2 * 0.01f);
		}
	}
}
