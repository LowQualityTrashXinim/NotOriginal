using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class PaleTasselSpear : StarArm
	{
		public override int Stars => 3;
		public override Grip Grip => Grip.Spear;
		public override ArmStyle Style => ArmStyle.Flurry;
		protected override int Speed => 15;

		protected override void Bonus(Player p, ArmState s, NPC n, ElementShot shot, ref NPC.HitModifiers m) {
			if (shot.kind == Attack.Normal) m.SourceDamage += 0.2f;
		}
	}
}
