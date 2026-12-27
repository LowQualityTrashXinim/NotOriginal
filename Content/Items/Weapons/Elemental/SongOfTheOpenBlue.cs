using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class SongOfTheOpenBlue : StarArm
	{
		public override Grip Grip => Grip.Tome;
		public override ArmStyle Style => ArmStyle.Volley;
		protected override int Speed => 14;

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (Plain(shot) && Every(s, 0.3f)) Stack(s, 3, 6f);
		}

		protected override void Bonus(Player p, ArmState s, NPC n, ElementShot shot, ref NPC.HitModifiers m) {
			if (Plain(shot)) m.SourceDamage += 0.07f * s.count[2];
		}

		public override (int now, int max) Gauge(Player p, ArmState s) => (s.count[2], 3);
	}
}
