using System;
using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class CliffholdBolt : StarArm
	{
		public override Grip Grip => Grip.Spear;
		public override ArmStyle Style => ArmStyle.Charger;
		protected override int Speed => 22;

		protected override void Draw(Player p, ArmState s, float away) {
			if (E(p).from > 0) Start(s, 10f);
		}

		protected override void Bonus(Player p, ArmState s, NPC n, ElementShot shot, ref NPC.HitModifiers m) {
			if (Charge(shot)) m.SourceDamage += On(s) ? 0.24f : 0.12f;
		}

		protected override void Hold(Player p, ArmState s) => p.spikedBoots = Math.Max(p.spikedBoots, 1);
	}
}
