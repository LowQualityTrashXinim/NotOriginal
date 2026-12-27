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
	/// <summary>Stone sword of someone the oldest god of contracts once let off with a warning.</summary>
	public class OutlandersBedrock : ElementalArm
	{
		public override Element Element => Element.Stone;
		public override Grip Grip => Grip.Sword;
		public override ArmStyle Style => ArmStyle.Duelist;
		protected override int Speed => 18;
		protected override float SkillCooldown => 7f;
		protected override float BurstCooldown => 17f;

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			Swing(p, aim, SwingMode.Down, 0.9f, Attack.Charged, 12);
			Later(p, 12, () => { if (p.HeldItem.type == Type) Swing(p, aim, SwingMode.Up, 0.9f, Attack.Charged, 12); });
		}
		protected override void Normal(Player p, ArmState s, Vector2 aim, int step) {
			base.Normal(p, s, aim, step);
			if (step == Combo - 1) Later(p, 8, () => Blast(p, p.Center + aim * 60f, 3f, 0.6f, Attack.Normal, Element, 3f));
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			Vector2 at = Cursor(p, 24f);
			Blast(p, at, 5f, 2.2f, Attack.Skill, Element, 4f);
			Summon<MeteorBoulder>(p, at, Vector2.Zero, 0f, Attack.Skill);
			Sound(SoundID.Item88, at);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			for (int i = 0; i < 4; i++) Later(p, i * 12, () => Blast(p, p.Center, 9f, 0.9f, Attack.Burst, Element, 4f));
			Summon<StoneRing>(p, p.Center, Vector2.Zero, 0f, Attack.Burst);
			Sound(SoundID.Item89, p.Center);
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			ArmState s = S(p);
			if (!C(p, 4) || shot.kind != Attack.Burst || s.clock[4] > 0) return;
			s.clock[4] = 60;
			Mana(p, 15);
		}
	}
}
