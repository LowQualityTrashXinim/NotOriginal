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
	/// <summary>Wind bow of a scholar who spent a hundred years on one riddle, and expects respect.</summary>
	public class ThousandYearPuzzle : ElementalArm
	{
		public override Element Element => Element.Wind;
		public override Grip Grip => Grip.Bow;
		public override ArmStyle Style => ArmStyle.Reactor;
		protected override int Speed => 19;
		protected override float SkillCooldown => 8f;
		protected override float BurstCooldown => 18f;
		public override int Combo => 4;
		protected override int ChargedMana => 8;
		protected override float ChargedTime => 2.0f;

		public override int Stars => 4;

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			Vector2 at = Cursor(p, 40f);
			Blast(p, at, 5f, 1.5f, Attack.Skill, Element, 4f);
			s.count[2] = 2;
			s.clock[2] = 900;
			Sound(SoundID.Item66, at);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Blast(p, p.Center, 7f, 1.8f, Attack.Burst, Element, 4f);
			Summon<WindPolygon>(p, p.Center, Vector2.Zero, 0f, Attack.Burst);
			Sound(SoundID.Item66, p.Center);
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			ArmState s = S(p);
			if (shot.kind != Attack.Charged || s.count[2] <= 0 || s.time > 0) return;
			s.time = 20;
			s.count[2]--;
			Pull(target.Center, 10f, 10f);
			Blast(p, target.Center, 6f, 1f, Attack.Skill, Element, 0f);
		}

		public override (int now, int max) Gauge(Player p, ArmState s) => (s.count[2], 2);
	}
}
