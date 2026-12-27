using Terraria;
using Terraria.ID;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class StormdiggersShovel : StarArm
	{
		public override Grip Grip => Grip.Spear;
		public override ArmStyle Style => ArmStyle.Duelist;
		protected override int Speed => 20;

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (Shocked(n) && Every(s, 1f)) Chain(p, n, shot, 2, 0.45f);
			if (Main.rand.NextFloat() < 0.15f) n.AddBuff(BuffID.Electrified, 240);
		}
	}
}
