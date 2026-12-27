using Terraria;
using Terraria.ID;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class BreezeRefrain : StarArm
	{
		public override Grip Grip => Grip.Bow;
		public override ArmStyle Style => ArmStyle.Barrage;
		protected override int Speed => 10;

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (!crit || !Every(s, 0.5f)) return;
			Stack(s, 5, 10f);
			if (s.count[2] < 5) return;
			s.count[2] = 0;
			E(p).Rally(0.18f, 12f);
			Sound(SoundID.Item26 with { Volume = 0.6f }, p.Center);
		}

		public override (int now, int max) Gauge(Player p, ArmState s) => (s.count[2], 5);
	}
}
