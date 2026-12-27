using Terraria;
using Terraria.ID;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class HomecomingFang : StarArm
	{
		public override Grip Grip => Grip.Greatsword;
		public override ArmStyle Style => ArmStyle.Crusher;
		protected override int Speed => 34;

		protected override void Draw(Player p, ArmState s, float away) {
			if (away < 5f || !Every(s, 14f)) return;
			Start(s, 10f);
			Blast(p, p.Center, 8f, 2.8f, Attack.Skill, Element.None, 8f);
			Sound(SoundID.Item74, p.Center);
		}

		protected override void Hold(Player p, ArmState s) {
			if (On(s)) Power(p, 0.2f);
		}
	}
}
