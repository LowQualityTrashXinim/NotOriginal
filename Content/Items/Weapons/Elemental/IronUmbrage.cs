using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class IronUmbrage : StarArm
	{
		public override int Stars => 3;
		public override Grip Grip => Grip.Greatsword;
		public override ArmStyle Style => ArmStyle.Charger;
		protected override int Speed => 32;

		protected override void Bonus(Player p, ArmState s, NPC n, ElementShot shot, ref NPC.HitModifiers m) {
			if (Charge(shot) && Hurt(p)) m.SourceDamage += 0.35f;
		}

		protected override void Hold(Player p, ArmState s) {
			if (Hurt(p)) p.noKnockback = true;
		}

		protected override bool FreeCharge(Player p, ArmState s) => Hurt(p);

		static bool Hurt(Player p) => p.statLife < p.statLifeMax2 * 0.7f;
	}
}
