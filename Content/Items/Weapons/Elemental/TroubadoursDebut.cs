using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class TroubadoursDebut : StarArm
	{
		public override Grip Grip => Grip.Tome;
		public override ArmStyle Style => ArmStyle.Duelist;
		protected override int Speed => 20;

		protected override void Draw(Player p, ArmState s, float away) {
			if (!Every(s, 25f)) return;
			s.count[3] = Main.rand.Next(3);
			Start(s, 10f);
			Sound(SoundID.Item26, p.Center);
			CombatText.NewText(p.Hitbox, new Color(255, 220, 140), Language.GetTextValue("Mods.NotOriginal.Elements.Song" + s.count[3]));
		}

		protected override void Hold(Player p, ArmState s) {
			if (!On(s)) return;
			if (s.count[3] == 0) Power(p, 0.35f);
			else if (s.count[3] == 1) p.GetCritChance(DamageClass.Generic) += 30f;
			else E(p).mastery += 120f;
		}

		protected override float Pace(Player p, ArmState s) => On(s) && s.count[3] == 2 ? 1.3f : 1f;
	}
}
