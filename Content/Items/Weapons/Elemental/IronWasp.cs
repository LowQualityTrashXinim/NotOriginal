using Terraria;
using Terraria.ID;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class IronWasp : StarArm
	{
		public override Grip Grip => Grip.Sword;
		public override ArmStyle Style => ArmStyle.Flurry;
		protected override int Speed => 13;

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (Main.rand.NextBool(5)) n.AddBuff(BuffID.Poisoned, 300);
			if (Ailing(n) && Every(s, 1f)) Stack(s, 3, 6f);
		}

		protected override void Hold(Player p, ArmState s) => Power(p, 0.08f * s.count[2]);

		public override (int now, int max) Gauge(Player p, ArmState s) => (s.count[2], 3);
	}
}
