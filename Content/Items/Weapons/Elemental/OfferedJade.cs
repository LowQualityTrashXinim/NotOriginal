using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class OfferedJade : StarArm
	{
		public override Grip Grip => Grip.Tome;
		public override ArmStyle Style => ArmStyle.Duelist;
		protected override int Speed => 20;

		protected override void Draw(Player p, ArmState s, float away) {
			if (away >= 5f) Start(s, 12f);
		}

		protected override void Hold(Player p, ArmState s) {
			if (!On(s)) return;
			p.statLifeMax2 += 50;
			E(p).mastery += 60f;
			Power(p, 0.16f);
		}
	}
}
