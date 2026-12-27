using Terraria;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class VigilHymn : StarArm
	{
		public override Grip Grip => Grip.Spear;
		public override ArmStyle Style => ArmStyle.Duelist;
		protected override int Speed => 20;

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (!Ailing(n)) return;
			Start(s, 12f);
			if (Every(s, 3f)) Mana(p, 10);
		}

		protected override void Hold(Player p, ArmState s) {
			if (On(s)) p.GetCritChance(DamageClass.Generic) += 14f;
		}
	}
}
