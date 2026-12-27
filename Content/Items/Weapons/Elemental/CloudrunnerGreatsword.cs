using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class CloudrunnerGreatsword : StarArm
	{
		public override int Stars => 3;
		public override Grip Grip => Grip.Greatsword;
		public override ArmStyle Style => ArmStyle.Duelist;
		protected override int Speed => 28;

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (Every(s, 0.5f)) Stack(s, 4, 6f);
		}

		protected override void Hold(Player p, ArmState s) => Power(p, 0.06f * s.count[2]);

		public override (int now, int max) Gauge(Player p, ArmState s) => (s.count[2], 4);
	}
}
