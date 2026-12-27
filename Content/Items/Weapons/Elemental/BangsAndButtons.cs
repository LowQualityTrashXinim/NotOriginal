using Microsoft.Xna.Framework;
using Terraria;
using NotOriginal.Common.Elements;
using NotOriginal.Content.Projectiles.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class BangsAndButtons : StarArm
	{
		public override Grip Grip => Grip.Tome;
		public override ArmStyle Style => ArmStyle.Charger;
		protected override int Speed => 26;

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (!Charge(shot)) {
				s.clock[4] = 360;
				return;
			}
			Start(s, 6f);
			if (Every(s, 0.5f)) for (int i = -1; i <= 1; i += 2) Bolt(p, n.Center - new Vector2(0f, 10f), new Vector2(i * 3f, -6f), 0.1f, Attack.Skill, Element.None, Look.Cracker, Fly.Lob, 2.5f, 0.4f);
		}

		protected override void Bonus(Player p, ArmState s, NPC n, ElementShot shot, ref NPC.HitModifiers m) {
			if (Charge(shot) && s.clock[4] > 0) m.SourceDamage += 0.24f;
		}

		protected override void Hold(Player p, ArmState s) {
			if (On(s)) Power(p, 0.1f);
		}

		protected override Look Shot => Look.Cracker;
	}
}
