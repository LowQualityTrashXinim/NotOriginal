using Terraria;
using Terraria.ID;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class Emberspring : StarArm
	{
		public override Grip Grip => Grip.Sword;
		public override ArmStyle Style => ArmStyle.Duelist;
		protected override int Speed => 18;

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (Ailing(n)) Start(s, 12f);
			if (Main.rand.NextFloat() < 0.15f) n.AddBuff(BuffID.OnFire3, 240);
		}

		protected override void Hold(Player p, ArmState s) {
			if (On(s)) Power(p, 0.16f);
		}
	}
}
