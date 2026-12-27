using Microsoft.Xna.Framework;
using Terraria;
using NotOriginal.Common.Elements;
using NotOriginal.Content.Projectiles.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class CatchOfTheDay : StarArm
	{
		public override Grip Grip => Grip.Greatsword;
		public override ArmStyle Style => ArmStyle.Charger;
		protected override int Speed => 32;

		protected override void Bonus(Player p, ArmState s, NPC n, ElementShot shot, ref NPC.HitModifiers m) {
			if (Charge(shot)) m.SourceDamage += 0.1f;
		}

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (Charge(shot) && Every(s, 10f)) Summon<BigTuna>(p, n.Center - new Vector2(0f, 420f), Vector2.Zero, 0f, Attack.Skill).ground = n.Center.Y;
		}
	}
}
