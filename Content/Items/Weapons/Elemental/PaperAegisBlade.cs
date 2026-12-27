using Terraria;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class PaperAegisBlade : StarArm
	{
		public override Grip Grip => Grip.Sword;
		public override ArmStyle Style => ArmStyle.Guardian;
		protected override int Speed => 22;

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (Charge(shot) && Every(s, 12f)) E(p).Shield(p.statLifeMax2 * 8 / 100, 480);
		}

		protected override void Bonus(Player p, ArmState s, NPC n, ElementShot shot, ref NPC.HitModifiers m) {
			if (Plain(shot) && E(p).shield > 0) m.SourceDamage += 0.18f;
		}

		protected override void Hold(Player p, ArmState s) {
			if (E(p).shield > 0) p.GetCritChance(DamageClass.Generic) += 8f;
		}
	}
}
