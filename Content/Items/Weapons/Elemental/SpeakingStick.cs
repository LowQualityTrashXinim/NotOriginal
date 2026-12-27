using Terraria;
using Terraria.ID;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class SpeakingStick : StarArm
	{
		public override Grip Grip => Grip.Greatsword;
		public override ArmStyle Style => ArmStyle.Duelist;
		protected override int Speed => 28;

		public override void OnHurt(Player p, ArmState s, Player.HurtInfo info) => Start(s, 8f);

		protected override void Hold(Player p, ArmState s) {
			if (On(s) || Sick(p)) Power(p, 0.2f);
		}

		// Potion Sickness and the weapons' own cooldown buffs don't count.
		static bool Sick(Player p) {
			for (int i = 0; i < Player.MaxBuffs; i++) {
				int b = p.buffType[i];
				if (p.buffTime[i] > 0 && b < BuffID.Count && Main.debuff[b] && !BuffID.Sets.NurseCannotRemoveDebuff[b] && b != BuffID.PotionSickness) return true;
			}
			return false;
		}
	}
}
