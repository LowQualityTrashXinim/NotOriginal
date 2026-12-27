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
	/// <summary>Stone bow of a girl who writes everything down, and of the stone puppy that eats everything up.</summary>
	public class NaturalistsFieldBow : ElementalArm
	{
		public override Element Element => Element.Stone;
		public override Grip Grip => Grip.Bow;
		public override ArmStyle Style => ArmStyle.Caller;
		protected override int Speed => 18;
		protected override float SkillCooldown => 14f;
		protected override float BurstCooldown => 17f;
		public override int Combo => 3;
		protected override float ChargedTime => 2.0f;

		public override Light Light => Light.Moon;

		protected override bool SkillReady(Player p, ArmState s) => s.skill <= 0 || s.time <= 0 && Find<PebblePup>(p) != null;

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			Bolt(p, p.MountedCenter + aim * 20f, aim * 18f, 2.1f, Attack.Charged, Element, Look.Spike, Fly.Straight, pierce: 2, strong: true);
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			PebblePup pup = Find<PebblePup>(p);
			if (pup != null && s.time <= 0) {
				s.time = ++s.count[0] % 3 == 0 ? 300 : 18;
				pup.Feed();
				return;
			}
			s.skill = Cool(p, SkillCooldown);
			s.count[0] = 0;
			Summon<PebblePup>(p, p.Center, new Vector2(aim.X * 6f, -6f), 0f, Attack.Skill);
			if (!C(p, 1)) return;
			s.count[1] = 6;
			s.clock[1] = 900;
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			p.GetModPlayer<Common.Players.StylePlayer>().Mend(p.statLifeMax2 * 0.18f, 12f);
			if (Find<PebblePup>(p) is { } pup) pup.Renew();
			else Summon<PebblePup>(p, p.Center, new Vector2(aim.X * 6f, -6f), 0f, Attack.Skill);
			Sound(SoundID.Item29, p.Center);
		}

		public override void HoldArm(Player p, ArmState s) {
			if (Find<PebblePup>(p) == null) return;
			if (C(p, 4)) p.statDefense += p.statDefense / 4;
			if (C(p, 6)) E(p).moonBoost += 0.25f;
		}

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			ArmState s = S(p);
			if (s.count[1] > 0) m.SourceDamage.Flat += p.statDefense * 0.8f;
			if (C(p, 2) && shot.kind == Attack.Skill) m.CritDamage += 0.5f;
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			ArmState s = S(p);
			if (s.count[1] > 0) s.count[1]--;
			if (shot.kind == Attack.Skill) Weaken(target, Element, 480);
		}

		public override void AnyReaction(Player p, ArmState s, Reaction r, Element with, NPC target) {
			if (E(p).blessed && r == Reaction.Crystallize && C(p, 1)) { s.count[1] = 6; s.clock[1] = 900; }
		}

		public override (int now, int max) Gauge(Player p, ArmState s) => (Find<PebblePup>(p) == null ? 0 : s.count[0] % 3, 3);
	}
}
