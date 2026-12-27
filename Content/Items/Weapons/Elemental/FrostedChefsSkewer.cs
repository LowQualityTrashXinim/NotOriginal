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
	/// <summary>Ice spear of a very strict chef: cold sweets for the enemy, a warm meal for you.</summary>
	public class FrostedChefsSkewer : ElementalArm
	{
		public override Element Element => Element.Ice;
		public override Grip Grip => Grip.Spear;
		public override ArmStyle Style => ArmStyle.Mender;
		protected override int Speed => 19;
		protected override float SkillCooldown => 14f;
		protected override float BurstCooldown => 16f;

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			Swing(p, aim, SwingMode.Up, 1.5f, Attack.Charged, reach: 1.1f);
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			Blast(p, p.Center + aim * 40f, 6f, 1.3f, Attack.Skill, Element, 4f);
			Summon<ParfaitCart>(p, p.Center, Vector2.Zero, 0f, Attack.Skill);
			if (C(p, 1)) s.clock[1] = 900;
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Blast(p, p.Center, 8f, 2.6f, Attack.Burst, Element, 4f);
			E(p).Heal(p.statLifeMax2 * 0.08f);
			p.GetModPlayer<Common.Players.StylePlayer>().Mend(p.statLifeMax2 * (C(p, 4) ? 0.2f : 0.1f), C(p, 4) ? 15f : 9f);
			if (C(p, 4)) Mana(p, 40);
			if (C(p, 1)) s.clock[1] = 900;
			Sound(SoundID.Item30, p.Center);
		}

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			ArmState s = S(p);
			if (s.clock[1] > 0 && shot.element == Element) m.CritDamage += 0.45f;
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			ArmState s = S(p);
			if (shot.kind is Attack.Skill or Attack.Burst) Weaken(target, ElementNPC.Of(target).aura == Element.Water ? Element.Water : Element, 720);
		}
	}
}
