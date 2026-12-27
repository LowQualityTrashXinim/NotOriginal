using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class OrchardHook : StarArm
	{
		public override Grip Grip => Grip.Greatsword;
		public override ArmStyle Style => ArmStyle.Diver;
		protected override int Speed => 30;

		protected override void Bonus(Player p, ArmState s, NPC n, ElementShot shot, ref NPC.HitModifiers m) {
			if (shot.kind == Attack.Plunge && Main.rand.NextBool(5)) m.SetCrit();
		}

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (shot.kind == Attack.Plunge) Start(s, 10f);
		}

		protected override void Hold(Player p, ArmState s) {
			if (On(s)) Power(p, 0.18f);
		}
	}
}
