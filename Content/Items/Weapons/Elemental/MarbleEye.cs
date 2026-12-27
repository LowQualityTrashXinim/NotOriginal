using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class MarbleEye : StarArm
	{
		public override Grip Grip => Grip.Tome;
		public override ArmStyle Style => ArmStyle.Duelist;
		protected override int Speed => 20;

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (s.clock[1] <= 0 && Main.rand.NextBool() && Every(s, 7f)) Chain(p, n, shot, 4, 0.9f);
		}
	}
}
