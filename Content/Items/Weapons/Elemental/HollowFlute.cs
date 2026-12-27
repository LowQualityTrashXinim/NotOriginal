using Terraria;
using Terraria.ID;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class HollowFlute : StarArm
	{
		public override Grip Grip => Grip.Sword;
		public override ArmStyle Style => ArmStyle.Flurry;
		protected override int Speed => 13;

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (++s.count[3] < 5) return;
			s.count[3] = 0;
			Sound(SoundID.Item26 with { Volume = 0.6f }, n.Center);
			Pop(p, n.Center, 5f, shot, 1.2f);
		}

		public override (int now, int max) Gauge(Player p, ArmState s) => (s.count[3], 5);
	}
}
