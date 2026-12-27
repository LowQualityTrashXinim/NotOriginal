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
	/// <summary>Stone sword of a smith who works to music: skates, a steady beat, and a record that opens enemies up.</summary>
	public class ForgebeatBlade : ElementalArm
	{
		public override Element Element => Element.Stone;
		public override Grip Grip => Grip.Sword;
		public override ArmStyle Style => ArmStyle.Caller;
		protected override int Speed => 17;
		protected override float SkillCooldown => 14f;
		protected override float BurstCooldown => 17f;

		protected override Element Infusion(Player p, ArmState s) => s.stance > 0 ? Element : Element.None;
		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			p.velocity = aim * 16f;
			p.SetImmuneTimeForAllTypes(12);
			Swing(p, aim, SwingMode.Thrust, 1.5f, Attack.Skill, 16, 1.2f, Element, true);
			s.stance = C(p, 1) ? 780 : 540;
			s.stacks = 0;
			if (C(p, 4)) {
				s.count[4] = 6;
				s.clock[4] = 900;
			}
			Sound(SoundID.Item22, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Blast(p, p.Center, 8f, 2.2f, Attack.Burst, Element, 6f);
			p.GetModPlayer<Common.Players.StylePlayer>().Mend(p.statLifeMax2 * 0.1f, 8f);
			if (Find<BeatDisc>(p) is { } disc) disc.Replay();
			else for (int i = 1; i <= 2; i++) Later(p, i * 30, () => Blast(p, p.Center, 8f, 1f, Attack.Burst, Element, 4f));
		}

		public override void HoldArm(Player p, ArmState s) {
			if (s.stance <= 0) return;
			p.moveSpeed += 0.6f;
			p.maxRunSpeed += 3f;
			p.accRunSpeed += 3f;
			if (C(p, 1)) p.noKnockback = true;
		}

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			ArmState s = S(p);
			if (shot.kind == Attack.Burst) m.SourceDamage.Flat += p.statDefense;
			if (s.stance > 0 && shot.kind is Attack.Normal or Attack.Plunge) m.SourceDamage.Flat += p.statDefense * (C(p, 6) ? 1.6f : 0.6f);
			if (s.count[4] > 0 && shot.kind != Attack.Reaction) m.SourceDamage.Flat += p.statDefense * 0.65f;
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			ArmState s = S(p);
			if (s.count[4] > 0) s.count[4]--;
			if (s.stance <= 0 || shot.kind is not (Attack.Normal or Attack.Plunge)) return;
			if (C(p, 6) && s.clock[6] <= 0) {
				s.clock[6] = 90;
				E(p).Heal(p.statLifeMax2 * 0.02f);
			}
			if (s.time > 0 || ++s.stacks < 6) return;
			s.time = 300;
			s.stacks = 0;
			Summon<BeatDisc>(p, p.Center, Vector2.Zero, 0f, Attack.Skill);
			Sound(SoundID.Item35, p.Center);
		}

		public override (int now, int max) Gauge(Player p, ArmState s) => (s.stacks, s.stance > 0 ? 6 : 0);
	}
}
