using Terraria;
using Terraria.ID;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class WhiteThunderRing : StarArm
	{
		public override Grip Grip => Grip.Tome;
		public override ArmStyle Style => ArmStyle.Duelist;
		protected override int Speed => 20;

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (Shocked(n)) Start(s, 8f);
			if (Main.rand.NextBool(5)) n.AddBuff(BuffID.Electrified, 240);
		}

		protected override void Hold(Player p, ArmState s) {
			if (On(s)) for (int i = 0; i < E(p).element.Length; i++) E(p).element[i] += 0.12f;
		}
	}
}
