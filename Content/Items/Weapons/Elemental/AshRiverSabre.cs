using Microsoft.Xna.Framework;
using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class AshRiverSabre : StarArm
	{
		public override Grip Grip => Grip.Sword;
		public override ArmStyle Style => ArmStyle.Charger;
		protected override int Speed => 22;

		protected override void Bonus(Player p, ArmState s, NPC n, ElementShot shot, ref NPC.HitModifiers m) {
			if (Charge(shot) && Main.rand.NextFloat() < 0.16f) m.SetCrit();
		}

		protected override void AfterCharge(Player p, ArmState s, Vector2 aim) => Start(s, 5f);

		protected override void Hold(Player p, ArmState s) {
			if (On(s) && s.stance % 60 == 0) Mana(p, 5);
		}
	}
}
