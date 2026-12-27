using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class Dawnweaver : StarArm
	{
		public override Grip Grip => Grip.Sword;
		public override ArmStyle Style => ArmStyle.Charger;
		protected override int Speed => 22;

		protected override void Bonus(Player p, ArmState s, NPC n, ElementShot shot, ref NPC.HitModifiers m) {
			if (Charge(shot)) m.SourceDamage += p.statMana < p.statManaMax2 / 2 ? 0.36f : 0.16f;
		}
	}
}
