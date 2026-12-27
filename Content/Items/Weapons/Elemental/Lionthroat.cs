using Terraria;
using Terraria.ID;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class Lionthroat : StarArm
	{
		public override Grip Grip => Grip.Sword;
		public override ArmStyle Style => ArmStyle.Duelist;
		protected override int Speed => 18;

		protected override void Bonus(Player p, ArmState s, NPC n, ElementShot shot, ref NPC.HitModifiers m) {
			if (Hot(n) || Shocked(n)) m.SourceDamage += 0.24f;
		}

		protected override void Kill(Player p, ArmState s, NPC n) {
			if (!Hot(n) && !Shocked(n)) return;
			Sound(SoundID.Roar with { Volume = 0.4f, Pitch = 0.3f }, n.Center);
			Blast(p, n.Center, 7f, 0.8f, Attack.Skill, Element.None, 7f);
		}
	}
}
