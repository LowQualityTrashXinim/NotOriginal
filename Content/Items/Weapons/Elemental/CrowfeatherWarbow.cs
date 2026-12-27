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
	/// <summary>Lightning bow of a general with wings on her back and orders in her hand.</summary>
	public class CrowfeatherWarbow : ElementalArm
	{
		public override Element Element => Element.Lightning;
		public override Grip Grip => Grip.Bow;
		public override ArmStyle Style => ArmStyle.Finisher;
		protected override int Speed => 20;
		protected override float SkillCooldown => 10f;
		protected override float BurstCooldown => 15f;
		public override int Combo => 4;
		protected override int ChargedMana => 8;
		protected override float ChargedTime => 2.0f;

		public override int Stars => 4;

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			ArmBolt b = Bolt(p, p.MountedCenter + aim * 20f, aim * 19f, 2.2f, Attack.Charged, Element, Look.Arrow, Fly.Straight, strong: true);
			if (s.clock[1] <= 0) {
				b.Projectile.penetrate = 2;
				return;
			}
			s.clock[1] = 0;
			b.onEnd = at => Later(p, 20, () => {
				Blast(p, at, 5f, 1.6f, Attack.Skill, Element, 4f);
				E(p).Rally(0.2f, 6f);
			});
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			p.velocity = new Vector2(-Math.Sign(aim.X) * 12f, -5f);
			p.SetImmuneTimeForAllTypes(12);
			s.clock[1] = 600;
			Sound(SoundID.Item24, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Vector2 at = Cursor(p, 40f);
			Blast(p, at, 5f, 3.0f, Attack.Burst, Element, 4f);
			for (int i = 0; i < 4; i++) { int k = i; Later(p, 14 + k * 6, () => Blast(p, at + new Vector2((k - 1.5f) * 80f, 0f), 4f, 0.7f, Attack.Burst, Element, 2f)); }
			E(p).Rally(0.2f, 6f);
			Sound(SoundID.Item122, at);
		}
	}
}
