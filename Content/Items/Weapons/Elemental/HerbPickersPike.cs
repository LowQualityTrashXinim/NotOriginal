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
	/// <summary>Grass spear of a little helper with a big basket, and no patience for skipped meals.</summary>
	public class HerbPickersPike : ElementalArm
	{
		public override Element Element => Element.Grass;
		public override Grip Grip => Grip.Spear;
		public override ArmStyle Style => ArmStyle.Mender;
		protected override int Speed => 19;
		protected override float SkillCooldown => 14f;
		protected override float BurstCooldown => 18f;
		public override int Combo => 5;
		protected override int ChargedMana => 8;
		protected override float ChargedTime => 1.3f;

		public override int Stars => 4;

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			Summon<HerbBasket>(p, p.Center + new Vector2(p.direction * 36f, 0f), Vector2.Zero, 0f, Attack.Skill);
			Sound(SoundID.Item1, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Blast(p, p.Center, 7f, 1.6f, Attack.Burst, Element, 4f);
			HerbBasket basket = Summon<HerbBasket>(p, p.Center, Vector2.Zero, 0f, Attack.Burst);
			basket.busy = true;
			basket.Projectile.timeLeft = 360;
			s.stance = 360;
			Sound(SoundID.Item29, p.Center);
		}

		public override void HoldArm(Player p, ArmState s) {
			if (s.stance <= 0) return;
			p.moveSpeed += 0.3f;
			p.maxRunSpeed += 2f;
			p.accRunSpeed += 2f;
		}
	}
}
