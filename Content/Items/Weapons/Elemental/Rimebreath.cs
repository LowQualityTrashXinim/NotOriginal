using Terraria;
using Terraria.ID;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class Rimebreath : StarArm
	{
		public override Grip Grip => Grip.Spear;
		public override ArmStyle Style => ArmStyle.Charger;
		protected override int Speed => 22;

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (Charge(shot)) n.AddBuff(BuffID.Frostburn, 240);
			if (!Soaked(n) && !Cold(n)) return;
			if (Every(s, 12f)) E(p).CutAll(1.5f);
			Start(s, 12f);
		}

		protected override void Hold(Player p, ArmState s) {
			if (On(s)) Power(p, 0.18f);
		}
	}
}
