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
	/// <summary>Ice spear of a sister who works at night and skips the morning prayer.</summary>
	public class NightshiftLance : ElementalArm
	{
		public override Element Element => Element.Ice;
		public override Grip Grip => Grip.Spear;
		public override ArmStyle Style => ArmStyle.Finisher;
		protected override int Speed => 19;
		protected override float SkillCooldown => 6f;
		protected override float BurstCooldown => 15f;
		public override int Combo => 5;
		protected override int ChargedMana => 8;
		protected override float ChargedTime => 1.3f;

		public override int Stars => 4;

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			var near = Near(Cursor(p, 20f), 6f);
			if (near.Count > 0) {
				NPC n = near[0];
				Vector2 to = n.Center + new Vector2(Math.Sign(n.Center.X - p.Center.X) * (n.width / 2f + 26f), n.height / 2f - p.height) - new Vector2(p.width / 2f, 0f);
				if (!Collision.SolidCollision(to, p.width, p.height) && Collision.CanHitLine(p.Center, 1, 1, n.position, n.width, n.height)) {
					p.position = to;
					p.fallStart = (int)(p.position.Y / 16f);
					aim = (n.Center - p.Center).SafeNormalize(aim);
				}
			}
			p.SetImmuneTimeForAllTypes(16);
			Blast(p, p.Center + aim * 36f, 4f, 0.7f, Attack.Skill, Element, 4f);
			Vector2 way = aim;
			Later(p, 9, () => Blast(p, p.Center + way * 36f, 4f, 1.4f, Attack.Skill, Element, 4f));
			s.clock[1] = 300;
			Sound(SoundID.Item71, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Blast(p, p.Center, 7f, 1.2f, Attack.Burst, Element, 2f);
			Vector2 at = p.Center + aim * 60f;
			Later(p, 12, () => {
				Blast(p, at, 7f, 1.7f, Attack.Burst, Element, 5f);
				Summon<FrostLance>(p, at, Vector2.Zero, 0f, Attack.Burst);
			});
			Sound(SoundID.Item28, p.Center);
		}

		public override void HoldArm(Player p, ArmState s) {
			if (s.clock[1] > 0) p.GetCritChance(DamageClass.Generic) += 12f;
		}
	}
}
