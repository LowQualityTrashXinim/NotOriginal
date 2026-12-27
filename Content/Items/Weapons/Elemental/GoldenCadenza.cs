using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class GoldenCadenza : StarArm
	{
		public override Grip Grip => Grip.Greatsword;
		public override ArmStyle Style => ArmStyle.Duelist;
		protected override int Speed => 28;

		protected override void Hold(Player p, ArmState s) {
			if (Every(s, 10f)) {
				s.count[3] = s.count[3] % 3 + 1;
				Sound(SoundID.Item26 with { Volume = 0.4f }, p.Center);
			}
			if (s.count[3] == 1) Power(p, 0.2f);
			else if (s.count[3] == 2) p.GetCritChance(DamageClass.Generic) += 16f;
			else if (s.count[3] == 3) {
				E(p).mastery += 120f;
				Power(p, 0.08f);
			}
		}

		public override (int now, int max) Gauge(Player p, ArmState s) => (s.count[3], 3);
	}
}
