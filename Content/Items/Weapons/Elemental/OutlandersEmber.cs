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
	/// <summary>Fire sword of someone a whole nation lent its names to, for one night.</summary>
	public class OutlandersEmber : ElementalArm
	{
		public override Element Element => Element.Fire;
		public override Grip Grip => Grip.Sword;
		public override ArmStyle Style => ArmStyle.Finisher;
		protected override int Speed => 18;
		protected override float SkillCooldown => 14f;
		protected override float BurstCooldown => 18f;

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			Swing(p, aim, SwingMode.Down, 0.9f, Attack.Charged, 12);
			Later(p, 12, () => { if (p.HeldItem.type == Type) Swing(p, aim, SwingMode.Up, 0.9f, Attack.Charged, 12); });
		}
		protected override Element Infusion(Player p, ArmState s) => C(p, 6) && Find<ScorchHalo>(p) != null ? Element : Element.None;

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			Blast(p, p.Center, 5f, 1.0f, Attack.Skill, Element, 4f);
			Summon<ScorchHalo>(p, p.Center, Vector2.Zero, 0f, Attack.Skill).answers = down;
			if (C(p, 2)) E(p).Inspire(80f, 13f);
			Sound(SoundID.Item74, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			p.velocity.Y = -10f;
			p.SetImmuneTimeForAllTypes(24);
			Later(p, 8, () => {
				Blast(p, p.Center + aim * 50f, 8f, 3.8f, Attack.Burst, Element, 9f);
				Sound(SoundID.Item74, p.Center);
			});
			if (C(p, 4)) E(p).Rally(0.2f, 9f);
		}

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			ArmState s = S(p);
			if (C(p, 6) && shot.element == Element) m.CritDamage += 0.4f;
		}

		public override void AnyReaction(Player p, ArmState s, Reaction r, Element with, NPC target) {
			if (s.clock[1] > 0 || r is not (Reaction.Vaporize or Reaction.Melt or Reaction.Overload or Reaction.Burning or Reaction.Burgeon)) return;
			s.clock[1] = 60;
			Mana(p, 6);
		}
	}
}
