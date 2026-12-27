using Terraria;
using NotOriginal.Common.Elements;
using NotOriginal.Content.Projectiles.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class HeirOfTheNoonSun : StarArm
	{
		public override Grip Grip => Grip.Bow;
		public override ArmStyle Style => ArmStyle.Sniper;
		protected override int Speed => 28;

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (!Charge(shot) || !Every(s, 8f)) return;
			Drop(p, n, 1.2f, Look.Spike);
			s.count[4] = n.whoAmI + 1;
			s.clock[4] = 480;
		}

		protected override void Bonus(Player p, ArmState s, NPC n, ElementShot shot, ref NPC.HitModifiers m) {
			if (Charge(shot) && s.count[4] == n.whoAmI + 1) m.SourceDamage += 0.24f;
		}
	}
}
