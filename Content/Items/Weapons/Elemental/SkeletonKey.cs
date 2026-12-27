using System;
using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class SkeletonKey : StarArm
	{
		public override Grip Grip => Grip.Greatsword;
		public override ArmStyle Style => ArmStyle.Duelist;
		protected override int Speed => 28;

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			int found = ElementNPC.Of(n).aura != Element.None ? 1 : 0;
			for (int i = 0; i < NPC.maxBuffs; i++) if (n.buffTime[i] > 0 && Main.debuff[n.buffType[i]]) found++;
			if (found == 0) return;
			if (found > 1 || !On(s)) s.count[3] = Math.Min(2, found);
			Start(s, 12f);
		}

		protected override void Hold(Player p, ArmState s) {
			if (!On(s)) return;
			Power(p, 0.1f * s.count[3]);
			E(p).mastery += 60f * s.count[3];
		}

		public override (int now, int max) Gauge(Player p, ArmState s) => (On(s) ? s.count[3] : 0, 2);
	}
}
