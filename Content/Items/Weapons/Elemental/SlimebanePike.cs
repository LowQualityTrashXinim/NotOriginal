using Terraria;
using Terraria.ID;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class SlimebanePike : StarArm
	{
		public override int Stars => 3;
		public override Grip Grip => Grip.Spear;
		public override ArmStyle Style => ArmStyle.Duelist;
		protected override int Speed => 20;

		protected override void Bonus(Player p, ArmState s, NPC n, ElementShot shot, ref NPC.HitModifiers m) {
			if (n.aiStyle == NPCAIStyleID.Slime || n.type is NPCID.KingSlime or NPCID.QueenSlimeBoss) m.SourceDamage += 0.6f;
		}

		protected override void Hold(Player p, ArmState s) => p.noKnockback |= Near(p.Center, 6f).Exists(n => n.aiStyle == NPCAIStyleID.Slime);
	}
}
