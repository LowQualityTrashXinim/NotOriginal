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
	/// <summary>Ice tome of an old stargazer: a shield, a glass owl, and trouble for whoever is already frozen.</summary>
	public class ObsidianPsalter : ElementalArm
	{
		public override Element Element => Element.Ice;
		public override Grip Grip => Grip.Tome;
		public override ArmStyle Style => ArmStyle.Reactor;
		protected override int Speed => 24;
		protected override float SkillCooldown => 16f;
		protected override float BurstCooldown => 18f;
		public override int Combo => 3;
		protected override int ChargedMana => 12;
		protected override float ChargedTime => 1.4f;

		protected override void Normal(Player p, ArmState s, Vector2 aim, int step) {
			Bolt(p, p.MountedCenter + aim * 16f, aim * 11f, step == Combo - 1 ? 1.3f : 1f, Attack.Normal, Element, Look.Icicle, Fly.Homing);
		}

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			Vector2 at = Cursor(p, 40f);
			Later(p, 10, () => Blast(p, at, 5f, 1.8f, Attack.Charged, Element, 5f));
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			E(p).Shield((int)(p.statLifeMax2 * 0.15f + E(p).mastery * 0.2f), 1200);
			Summon<FrostOwl>(p, p.Center, Vector2.Zero, 0f, Attack.Skill);
			Sound(SoundID.Item28, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Vector2 at = Cursor(p, 45f);
			Blast(p, at, 7f, 2.4f, Attack.Burst, Element, 3f);
			var near = Near(at, 9f);
			for (int i = 0; i < Math.Min(3, near.Count); i++) {
				NPC n = near[i];
				Later(p, 60 + i * 6, () => { if (n.active) Blast(p, n.Center, 4f, 1f, Attack.Burst, Element, 3f); });
			}
			Sound(SoundID.Item120, at);
		}

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			ArmState s = S(p);
			if (shot.kind == Attack.Burst) m.SourceDamage += 0.0015f * E(p).mastery;
		}

		public override void AnyReaction(Player p, ArmState s, Reaction r, Element with, NPC target) {
			if (r is Reaction.Freeze or Reaction.Melt && Find<FrostOwl>(p) != null) Weaken(target, r == Reaction.Melt ? Element.Fire : Element.Water, 720);
		}
	}
}
