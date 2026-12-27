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
	/// <summary>Water tome of a singing deaconess. Sing along and feel better.</summary>
	public class ChoristersScore : ElementalArm
	{
		public override Element Element => Element.Water;
		public override Grip Grip => Grip.Tome;
		public override ArmStyle Style => ArmStyle.Mender;
		protected override int Speed => 22;
		protected override float SkillCooldown => 18f;
		protected override float BurstCooldown => 20f;
		public override int Combo => 3;
		protected override int ChargedMana => 10;
		protected override float ChargedTime => 1.4f;

		public override int Stars => 4;

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			Vector2 at = Cursor(p, 40f);
			Later(p, 10, () => Blast(p, at, 5f, 1.8f, Attack.Charged, Element, 5f));
		}

		protected override void Normal(Player p, ArmState s, Vector2 aim, int step) {
			Bolt(p, p.MountedCenter + aim * 16f, aim * 11f, step == Combo - 1 ? 1.3f : 1f, Attack.Normal, Element, Look.Splash, Fly.Homing);
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			Summon<SongRing>(p, p.Center, Vector2.Zero, 0f, Attack.Skill);
			Sound(SoundID.Item26, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			E(p).Heal(p.statLifeMax2 * 0.3f);
			for (int i = 0; i < 24; i++) Dust.NewDustPerfect(p.Center, DustID.BlueFairy, Main.rand.NextVector2CircularEdge(6f, 6f)).noGravity = true;
			Sound(SoundID.Item29, p.Center);
		}
	}
}
