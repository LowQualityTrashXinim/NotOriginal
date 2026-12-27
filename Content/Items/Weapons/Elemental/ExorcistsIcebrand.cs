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
	/// <summary>Ice greatsword of an exorcist who has never seen a ghost: they all run.</summary>
	public class ExorcistsIcebrand : ElementalArm
	{
		public override Element Element => Element.Ice;
		public override Grip Grip => Grip.Greatsword;
		public override ArmStyle Style => ArmStyle.Crusher;
		protected override int Speed => 31;
		protected override float SkillCooldown => 13f;
		protected override float BurstCooldown => 14f;
		public override int Combo => 4;
		protected override int ChargedMana => 12;
		protected override float ChargedTime => 1.3f;

		public override int Stars => 4;

		protected override Element Infusion(Player p, ArmState s) => s.stance > 0 ? Element : Element.None;
		protected override float Pace(Player p, ArmState s) => s.stance > 0 ? 1.1f : 1f;

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			Blast(p, p.Center, 6f, 1.9f, Attack.Skill, Element, 7f);
			s.stance = 600;
			Sound(SoundID.Item28, p.Center);
		}

		public override void StanceEnd(Player p, ArmState s) {
			var near = Near(p.Center, 24f);
			Vector2 at = near.Count > 0 ? near[0].Center : p.Center;
			Blast(p, at, 4f, 1.5f, Attack.Skill, Element, 4f);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Vector2 at = Cursor(p, 40f);
			for (int i = 0; i < 3; i++) Later(p, 6 + i * 12, () => {
				Blast(p, at, 5f, 1.3f, Attack.Burst, Element, 5f);
				Sound(SoundID.Item28, at);
			});
		}
	}
}
