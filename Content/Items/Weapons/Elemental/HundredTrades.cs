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
	/// <summary>Lightning sword of a woman with a license for everything, including this.</summary>
	public class HundredTrades : ElementalArm
	{
		public override Element Element => Element.Lightning;
		public override Grip Grip => Grip.Sword;
		public override ArmStyle Style => ArmStyle.Mender;
		protected override int Speed => 17;
		protected override float SkillCooldown => 15f;
		protected override float BurstCooldown => 14f;
		public override int Combo => 5;
		protected override int ChargedMana => 8;
		protected override float ChargedTime => 1.3f;

		public override int Stars => 4;

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			int cost = Math.Min(p.statLifeMax2 / 10, p.statLife - p.statLifeMax2 / 5);
			if (cost > 0) {
				p.statLife -= cost;
				CombatText.NewText(p.Hitbox, CombatText.DamagedFriendly, cost);
			}
			Summon<MendingRing>(p, p.Center, Vector2.Zero, 0f, Attack.Skill);
			Sound(SoundID.Item93, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Vector2 at = p.Center;
			int count = p.statLife < p.statLifeMax2 / 2 ? 12 : 7;
			for (int i = 0; i < count; i++) Later(p, i * 9, () => Blast(p, at, 6f, 0.38f, Attack.Burst, Element, 1f));
			Sound(SoundID.Item122, p.Center);
		}

		public override void HoldArm(Player p, ArmState s) {
			if (p.statLife < p.statLifeMax2 / 2) E(p).healing += 0.15f;
		}
	}
}
