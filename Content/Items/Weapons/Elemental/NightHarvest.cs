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
	/// <summary>Lightning bow of a farmer with bat ears and an old soul.</summary>
	public class NightHarvest : ElementalArm
	{
		public override Element Element => Element.Lightning;
		public override Grip Grip => Grip.Bow;
		public override ArmStyle Style => ArmStyle.Caller;
		protected override int Speed => 18;
		protected override float SkillCooldown => 14f;
		protected override float BurstCooldown => 17f;
		public override int Combo => 4;
		protected override int ChargedMana => 8;
		protected override float ChargedTime => 2.0f;

		public override int Stars => 4;

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			var near = Near(Cursor(p, 40f), 18f);
			for (int i = 0; i < Math.Min(5, near.Count); i++) {
				NPC n = near[i];
				Later(p, 4 + i * 9, () => { if (n.active) Blast(p, n.Center, 2f, 1.5f, Attack.Skill, Element, 2f); });
			}
			Sound(SoundID.Item103, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Vector2 at = Cursor(p, 30f);
			Blast(p, at, 6f, 1.8f, Attack.Burst, Element, 4f);
			Summon<EarEcho>(p, at, Vector2.Zero, 0f, Attack.Burst);
			Sound(SoundID.Item103, at);
		}

		public override void AnyReaction(Player p, ArmState s, Reaction r, Element with, NPC target) {
			if (r != Reaction.Electrocharge && !E(p).blessed || s.clock[1] > 0) return;
			s.clock[1] = 120;
			for (int i = 0; i < 2; i++) Later(p, 6 + i * 8, () => { if (target.active) Blast(p, target.Center, 2f, 0.6f, Attack.Skill, Element, 1f); });
		}
	}
}
