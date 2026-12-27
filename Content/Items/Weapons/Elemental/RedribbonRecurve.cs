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
	/// <summary>Fire bow of a scout with more spirit than sense.</summary>
	public class RedribbonRecurve : ElementalArm
	{
		public override Element Element => Element.Fire;
		public override Grip Grip => Grip.Bow;
		public override ArmStyle Style => ArmStyle.Sniper;
		protected override int Speed => 22;
		protected override float SkillCooldown => 14f;
		protected override float BurstCooldown => 14f;
		public override int Combo => 4;
		protected override int ChargedMana => 8;
		protected override float ChargedTime => 2.0f;

		public override int Stars => 4;

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			Summon<StrawDecoy>(p, Cursor(p, 24f), Vector2.Zero, 0f, Attack.Skill);
			Sound(SoundID.Item1, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Vector2 at = Cursor(p, 40f);
			for (int i = 0; i < 10; i++) Later(p, i * 12, () => Blast(p, at + Main.rand.NextVector2Circular(40f, 24f), 5f, 0.38f, Attack.Burst, Element, 1f));
			Sound(SoundID.Item5, p.Center);
		}

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			ArmState s = S(p);
			if (shot.kind == Attack.Charged && E(p).hitAt.Y < target.position.Y + target.height / 3f) m.SetCrit();
		}
	}
}
