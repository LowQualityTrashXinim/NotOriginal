using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using NotOriginal.Content.Projectiles.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	/// <summary>The Cragborn set: stronger with every kill.</summary>
	public abstract class CragbornArm : StarArm
	{
		protected override void Kill(Player p, ArmState s, NPC n) => Stack(s, 3, 30f);

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (!Boss(n) || ++s.count[3] < 20) return;
			s.count[3] = 0;
			Stack(s, 3, 30f);
		}

		protected override void Hold(Player p, ArmState s) => Power(p, 0.1f * s.count[2]);

		public override (int now, int max) Gauge(Player p, ArmState s) => (s.count[2], 3);
	}

	/// <summary>The Zephyr Guard set: critical hits help every other weapon you carry.</summary>
	public abstract class ZephyrGuardArm : StarArm
	{
		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (!crit || s.clock[1] > 0 || Main.rand.NextFloat() > 0.6f) return;
			Every(s, 8f);
			Mana(p, 20);
			E(p).CutAll(1.5f);
			for (int i = 0; i < 14; i++) Dust.NewDustPerfect(n.Center, DustID.GreenFairy, Main.rand.NextVector2Circular(4f, 4f), 0, default, 1.2f).noGravity = true;
		}
	}

	/// <summary>The Crownguard set: patience until the next critical hit.</summary>
	public abstract class CrownguardArm : StarArm
	{
		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (crit) s.count[2] = 0;
			else if (Every(s, 0.2f)) Stack(s, 5, 20f);
		}

		protected override void Hold(Player p, ArmState s) => p.GetCritChance(DamageClass.Generic) += 8f * s.count[2];

		public override (int now, int max) Gauge(Player p, ArmState s) => (s.count[2], 5);
	}

	/// <summary>The Playwright's set: a good charged attack gets an encore.</summary>
	public abstract class PlaywrightArm : StarArm
	{
		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (!Charge(shot) || s.clock[1] > 0 || Main.rand.NextFloat() > 0.4f) return;
			Every(s, 5f);
			s.count[3] = 1;
			Sound(SoundID.Item4 with { Volume = 0.6f }, p.Center);
		}

		protected override void AfterCharge(Player p, ArmState s, Vector2 aim) => s.count[3] = 0;

		protected override bool FreeCharge(Player p, ArmState s) => s.count[3] > 0;
		protected override float ChargedPace(Player p, ArmState s) => s.count[3] > 0 ? ChargedTime / 2f : ChargedTime;

		public override (int now, int max) Gauge(Player p, ArmState s) => (s.count[3], 1);
	}
}
