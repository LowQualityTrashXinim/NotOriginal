using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class MarksmansPromise : StarArm
	{
		public override int Stars => 3;
		public override Grip Grip => Grip.Bow;
		public override ArmStyle Style => ArmStyle.Sniper;
		protected override int Speed => 28;

		protected override void Bonus(Player p, ArmState s, NPC n, ElementShot shot, ref NPC.HitModifiers m) {
			if (WeakSpot(p, n)) m.SourceDamage += 0.24f;
		}
	}
}
