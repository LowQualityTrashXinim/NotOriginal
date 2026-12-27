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
	/// <summary>Fire spear of a cook who seasons first and asks later.</summary>
	public class ChiliOilHalberd : ElementalArm
	{
		public override Element Element => Element.Fire;
		public override Grip Grip => Grip.Spear;
		public override ArmStyle Style => ArmStyle.Caller;
		protected override int Speed => 19;
		protected override float SkillCooldown => 12f;
		protected override float BurstCooldown => 18f;
		public override int Combo => 5;
		protected override int ChargedMana => 8;
		protected override float ChargedTime => 1.3f;

		public override int Stars => 4;

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			Summon<SmokingWok>(p, p.Center + new Vector2(p.direction * 40f, 0f), Vector2.Zero, 0f, Attack.Skill);
			Sound(SoundID.Item20, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			for (int i = 0; i < 3; i++) Later(p, i * 8, () => Blast(p, p.Center, 6f, 0.7f, Attack.Burst, Element, 2f));
			Summon<FireWheel>(p, p.Center, Vector2.Zero, 0.65f, Attack.Burst);
			Sound(SoundID.Item74, p.Center);
		}
	}
}
