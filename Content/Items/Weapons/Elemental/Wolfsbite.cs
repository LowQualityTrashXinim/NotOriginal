using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class Wolfsbite : StarArm
	{
		public override Grip Grip => Grip.Sword;
		public override ArmStyle Style => ArmStyle.Charger;
		protected override int Speed => 22;

		protected override void Bonus(Player p, ArmState s, NPC n, ElementShot shot, ref NPC.HitModifiers m) {
			if (!Charge(shot)) return;
			m.SourceDamage += 0.16f;
			if (Main.rand.NextFloat() < 0.06f * s.count[2]) m.SetCrit();
		}

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (Every(s, 0.2f)) Stack(s, 4, 10f);
		}

		public override (int now, int max) Gauge(Player p, ArmState s) => (s.count[2], 4);
	}
}
