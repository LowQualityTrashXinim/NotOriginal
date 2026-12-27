using Terraria;
using Terraria.ID;
using NotOriginal.Common.Elements;
using NotOriginal.Content.Projectiles.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class RimefruitBranch : StarArm
	{
		public override Grip Grip => Grip.Tome;
		public override ArmStyle Style => ArmStyle.Duelist;
		protected override int Speed => 20;

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (s.clock[1] <= 0 && Main.rand.NextFloat() < 0.6f && Every(s, 7f)) Drop(p, n, Cold(n) ? 2.2f : 1.1f, Look.Icicle);
		}

		protected override void Extra(Player p, ArmState s, NPC n) => n.AddBuff(BuffID.Frostburn, 240);

		protected override Look Shot => Look.Icicle;
	}
}
