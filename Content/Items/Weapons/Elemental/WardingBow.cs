using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class WardingBow : StarArm
	{
		public override Grip Grip => Grip.Bow;
		public override ArmStyle Style => ArmStyle.Duelist;
		protected override int Speed => 18;

		protected override void Bonus(Player p, ArmState s, NPC n, ElementShot shot, ref NPC.HitModifiers m) {
			if (Plain(shot)) m.SourceDamage += p.statMana >= p.statManaMax2 * 0.9f ? 0.2f : 0.1f;
		}
	}
}
