using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class PairedJades : StarArm
	{
		public override int Stars => 3;
		public override Grip Grip => Grip.Tome;
		public override ArmStyle Style => ArmStyle.Volley;
		protected override int Speed => 14;

		protected override void Kill(Player p, ArmState s, NPC n) => Start(s, 15f);

		protected override void Hold(Player p, ArmState s) {
			if (!On(s)) return;
			Power(p, 0.12f);
			p.moveSpeed += 0.2f;
		}
	}
}
