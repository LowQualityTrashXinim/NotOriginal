using Terraria;
using Terraria.ID;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class Marrowlight : StarArm
	{
		public override Grip Grip => Grip.Tome;
		public override ArmStyle Style => ArmStyle.Volley;
		protected override int Speed => 14;

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (Main.rand.NextFloat() < 0.15f) n.AddBuff(BuffID.Poisoned, 300);
		}

		protected override void Bonus(Player p, ArmState s, NPC n, ElementShot shot, ref NPC.HitModifiers m) {
			if (n.poisoned || n.venom || ElementNPC.Of(n).Has(Element.Grass)) m.SourceDamage += 0.14f;
		}

		protected override void Hold(Player p, ArmState s) {
			foreach (Reaction r in new[] { Reaction.Bloom, Reaction.Hyperbloom, Reaction.Burgeon }) E(p).reaction[(int)r] += 0.6f;
		}
	}
}
